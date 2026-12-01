#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need kubectl jq

# build ENV — rendered overlay as a JSON array
build() { kubectl kustomize "overlays/$1" 2>/dev/null | kubectl create --dry-run=client -o json -f - 2>/dev/null | jq -s '[.[] | if .kind=="List" then .items[] else . end]' 2>/dev/null; }
q() { printf '%s' "$1" | jq -r "$2" 2>/dev/null; }
DEP='[.[]|select(.kind=="Deployment")][0]'
CM='[.[]|select(.kind=="ConfigMap")][0]'

section "Rendered overlays (kubectl kustomize overlays/<env>)"
dev=$(build dev); prod=$(build prod)
[ -n "$dev" ] && pass "overlays/dev builds" || fail "overlays/dev does not build" "kubectl kustomize overlays/dev"
[ -n "$prod" ] && pass "overlays/prod builds" || fail "overlays/prod does not build" "kubectl kustomize overlays/prod"
[ -n "$dev" ] && [ -n "$prod" ] || finish

[ "$(q "$dev" '[.[]|select(.kind!="Namespace")|.metadata.namespace]|unique|join(",")')" = lab-6-3-dev ] && [ "$(q "$dev" '[.[]|select(.kind=="Namespace")][0].metadata.name')" = lab-6-3-dev ] \
  && pass "dev: everything in namespace lab-6-3-dev (and the Namespace is included)" || fail "dev: objects are not all in lab-6-3-dev, or namespace.yaml is missing" "TODO 1"
[ "$(q "$dev" "$DEP.spec.replicas")" = 1 ] && pass "dev: 1 replica" || fail "dev: replicas is $(q "$dev" "$DEP.spec.replicas")" "TODO 2"
[ "$(q "$dev" "$CM.data.Mock__LatencyMs")" = 0 ] && [ "$(q "$dev" "$CM.data.Gateway__Provider")" = mock ] \
  && pass "dev: Mock__LatencyMs=0 merged into the generated ConfigMap" || fail "dev: the ConfigMap does not have Mock__LatencyMs=0 (and the base keys)" "TODO 3 — behavior: merge"
cmname=$(q "$dev" "$CM.metadata.name")
case "$cmname" in gateway-config-*) pass "dev: ConfigMap name carries a content hash ($cmname)";; *) fail "dev: ConfigMap is not hash-suffixed ($cmname)";; esac
[ "$(q "$dev" "$DEP.spec.template.spec.containers[0].envFrom[0].configMapRef.name")" = "$cmname" ] \
  && pass "dev: the Deployment points at the hashed name (config change ⇒ rollout)" || fail "dev: the Deployment does not reference $cmname"
[ "$(q "$dev" '[.[]|select(.kind=="HTTPRoute")][0].spec.hostnames|join(",")')" = dev.lab63.localhost ] && pass "dev: hostname dev.lab63.localhost" || fail "dev: wrong hostname" "TODO 4"

[ "$(q "$prod" '[.[]|select(.kind!="Namespace")|.metadata.namespace]|unique|join(",")')" = lab-6-3-prod ] && [ "$(q "$prod" '[.[]|select(.kind=="Namespace")][0].metadata.name')" = lab-6-3-prod ] \
  && pass "prod: everything in namespace lab-6-3-prod" || fail "prod: objects are not all in lab-6-3-prod" "TODO 5"
[ "$(q "$prod" "$DEP.spec.replicas")" = 3 ] && pass "prod: 3 replicas" || fail "prod: replicas is $(q "$prod" "$DEP.spec.replicas")" "TODO 6"
[ "$(q "$prod" "$DEP.spec.template.spec.containers[0].image")" = localhost:5001/ai-gateway:1.1.0 ] && pass "prod: image 1.1.0" || fail "prod: image is $(q "$prod" "$DEP.spec.template.spec.containers[0].image")" "TODO 7"
c="$DEP.spec.template.spec.containers[0]"
[ "$(q "$prod" "$c.resources.limits.memory")" = 512Mi ] && [ "$(q "$prod" "$c.readinessProbe.httpGet.path")" = /readyz ] \
  && pass "prod: memory limit 512Mi, rest of the container kept" || fail "prod: memory limit is $(q "$prod" "$c.resources.limits.memory") (or the patch replaced the whole container)" "TODO 8 — a strategic-merge patch merges containers by name"
[ "$(q "$prod" '[.[]|select(.kind=="PodDisruptionBudget")]|length')" = 1 ] && pass "prod: PodDisruptionBudget included" || fail "prod: no PodDisruptionBudget" "TODO 9"
[ "$(q "$prod" '[.[]|select(.kind=="HTTPRoute")][0].spec.hostnames|join(",")')" = lab63.localhost ] && pass "prod: hostname lab63.localhost" || fail "prod: wrong hostname" "TODO 10"
[ "$(q "$dev" '[.[]|select(.kind=="PodDisruptionBudget")]|length')" = 0 ] && [ "$(q "$dev" "$DEP.spec.template.spec.containers[0].image")" = localhost:5001/ai-gateway:1.0.0 ] \
  && pass "base stays environment-neutral (dev has no PDB and the base image)" || fail "prod settings leaked into dev — keep them in overlays/prod, not in base/"

section "Applied (kubectl apply -k overlays/dev && kubectl apply -k overlays/prod)"
need_cluster
for e in dev prod; do
  n=1; [ $e = prod ] && n=3
  host=lab63.localhost; [ $e = dev ] && host=dev.lab63.localhost
  if wait_until 120 deployment_available lab-6-3-$e ai-gateway $n; then pass "$e: $n pod(s) ready"; else fail "$e: deployment not ready in lab-6-3-$e" "kubectl apply -k overlays/$e"; continue; fi
  wait_until 60 sh -c "[ \"\$(curl -s -o /dev/null -w %{http_code} -H 'Host: $host' http://127.0.0.1:8088/readyz)\" = 200 ]" \
    && pass "$e: http://$host:8088 answers" || fail "$e: $host does not answer through the edge"
done
v=$(curl -s -H 'Host: lab63.localhost' http://127.0.0.1:8088/version)
case "$v" in *'"1.1.0"'*) pass "prod serves 1.1.0";; *) fail "prod does not serve 1.1.0 ($v)";; esac
finish
