#!/usr/bin/env bash
# Creates/destroys the course's local Kubernetes cluster (kind) plus a local image registry.
#
#   localhost:5001  → registry (push images here; the cluster pulls them as localhost:5001/...)
#   localhost:8088  → the cluster's Gateway (Traefik, NodePort 30080)  — from Module 4.4
#   localhost:3300  → Grafana inside the cluster (NodePort 30300)       — from Module 10
#
# Pattern from the kind docs: https://kind.sigs.k8s.io/docs/user/local-registry/
set -eu
. "$(cd "$(dirname "$0")/../.." && pwd)/bin/lib.sh"

KIND_IMAGE="${COURSE_KIND_NODE_IMAGE:-kindest/node:v1.37.0}"
TRAEFIK_CHART_VERSION="43.0.0"
METRICS_SERVER_CHART_VERSION="3.14.0"

registry_up() {
  if [ "$(docker inspect -f '{{.State.Running}}' "$REGISTRY_NAME" 2>/dev/null || true)" != "true" ]; then
    docker rm -f "$REGISTRY_NAME" >/dev/null 2>&1 || true
    docker run -d --restart=always -p "127.0.0.1:${REGISTRY_PORT}:5000" --network bridge \
      --name "$REGISTRY_NAME" registry:3.1.2 >/dev/null
    info "registry started on localhost:${REGISTRY_PORT}"
  fi
}

write_config() {
  cat <<EOF
kind: Cluster
apiVersion: kind.x-k8s.io/v1alpha4
name: ${CLUSTER_NAME}
nodes:
- role: control-plane
  image: ${KIND_IMAGE}
  labels:
    course.platform/node: main
  extraPortMappings:
  - containerPort: 30080   # Gateway API entry point (Traefik)
    hostPort: 8088
    listenAddress: "127.0.0.1"
  - containerPort: 30300   # Grafana (Module 10)
    hostPort: 3300
    listenAddress: "127.0.0.1"
containerdConfigPatches:
- |-
  [plugins."io.containerd.grpc.v1.cri".registry]
    config_path = "/etc/containerd/certs.d"
EOF
  if [ "${COURSE_KIND_CGROUPV1:-0}" = 1 ]; then
    # Only for old Linux hosts still on cgroup v1. Kubernetes ≥1.35 refuses cgroup v1 unless told otherwise.
    cat <<EOF
kubeadmConfigPatches:
- |
  kind: KubeletConfiguration
  failCgroupV1: false
EOF
  fi
}

cluster_up() {
  need docker kind kubectl helm
  docker info >/dev/null 2>&1 || bail "Docker is not running" "Start Docker Desktop / the docker service."
  registry_up
  if kind get clusters 2>/dev/null | grep -qx "$CLUSTER_NAME"; then
    info "cluster '$CLUSTER_NAME' already exists"
  else
    section "Creating kind cluster '$CLUSTER_NAME' (Kubernetes from $KIND_IMAGE, ~1–2 min)"
    write_config > "${TMPDIR:-/tmp}/course-kind.yaml"
    kind create cluster --config "${TMPDIR:-/tmp}/course-kind.yaml" --wait 120s
  fi
  # Tell each node's containerd that "localhost:5001" means the registry container.
  for node in $(kind get nodes --name "$CLUSTER_NAME"); do
    docker exec "$node" mkdir -p "/etc/containerd/certs.d/localhost:${REGISTRY_PORT}"
    printf '[host."http://%s:5000"]\n' "$REGISTRY_NAME" | docker exec -i "$node" cp /dev/stdin "/etc/containerd/certs.d/localhost:${REGISTRY_PORT}/hosts.toml"
  done
  docker network connect kind "$REGISTRY_NAME" >/dev/null 2>&1 || true
  # Document the registry for tools that look for it (KEP-1755).
  kubectl --context "$KCTX" apply -f - >/dev/null <<EOF
apiVersion: v1
kind: ConfigMap
metadata:
  name: local-registry-hosting
  namespace: kube-public
data:
  localRegistryHosting.v1: |
    host: "localhost:${REGISTRY_PORT}"
    help: "https://kind.sigs.k8s.io/docs/user/local-registry/"
EOF
  kubectl --context "$KCTX" wait --for=condition=Ready nodes --all --timeout=120s >/dev/null
  pass "cluster '$CLUSTER_NAME' ready (kubectl context: $KCTX)"
  pass "registry ready at $REGISTRY"
}

addon_metrics_server() {
  if h status metrics-server -n kube-system >/dev/null 2>&1; then return 0; fi
  info "installing metrics-server (resource metrics for 'kubectl top' and the HPA)…"
  h repo add metrics-server https://kubernetes-sigs.github.io/metrics-server/ >/dev/null 2>&1 || true
  h upgrade --install metrics-server metrics-server/metrics-server --version "$METRICS_SERVER_CHART_VERSION" \
    -n kube-system --set 'args={--kubelet-insecure-tls}' --wait --timeout 3m >/dev/null
}

addon_gateway() {
  if h status traefik -n traefik >/dev/null 2>&1; then return 0; fi
  info "installing Gateway API v1.7.0 CRDs (standard channel)…"
  k apply --server-side --force-conflicts -f "$COURSE_ROOT/platform/kind/gateway-api-v1.7.0-standard-crds.yaml" >/dev/null
  info "installing Traefik as the Gateway API implementation (NodePort 30080 → localhost:8088)…"
  h repo add traefik https://traefik.github.io/charts >/dev/null 2>&1 || true
  h upgrade --install traefik traefik/traefik --version "$TRAEFIK_CHART_VERSION" -n traefik --create-namespace \
    -f "$COURSE_ROOT/platform/kind/traefik-values.yaml" --wait --timeout 4m >/dev/null
  k apply -f "$COURSE_ROOT/platform/kind/gatewayclass.yaml" >/dev/null
}

addon_observability() {
  k apply -f "$COURSE_ROOT/platform/observability/lgtm.yaml" >/dev/null
  info "observability stack (grafana/otel-lgtm) starting — Grafana at http://localhost:3300 (first start ~1 min)…"
  k -n observability rollout status deploy/lgtm --timeout=240s >/dev/null
}

case "${1:-status}" in
  up) cluster_up ;;
  down)
    kind delete cluster --name "$CLUSTER_NAME" 2>/dev/null || true
    if [ "${2:-}" = "--all" ]; then docker rm -f "$REGISTRY_NAME" >/dev/null 2>&1 || true; info "registry removed"; fi
    pass "cluster deleted (registry kept so your images survive; 'course cluster down --all' removes it too)" ;;
  status)
    if cluster_running; then pass "cluster '$CLUSTER_NAME' running"; k get nodes; else fail "cluster not running" "course cluster up"; fi
    if [ "$(http_code "http://${REGISTRY}/v2/")" = 200 ]; then pass "registry reachable at $REGISTRY"; else fail "registry not reachable" "course cluster up"; fi ;;
  addons)
    need_cluster
    case "${2:-all}" in
      metrics-server) addon_metrics_server ;;
      gateway) addon_gateway ;;
      observability) addon_observability ;;
      all) addon_metrics_server; addon_gateway ;;
    esac
    pass "add-ons ready" ;;
  registry) registry_up; pass "registry ready at $REGISTRY" ;;
  config) write_config ;;
  *) echo "usage: course cluster up|down [--all]|status|addons [metrics-server|gateway|observability]"; exit 2 ;;
esac
