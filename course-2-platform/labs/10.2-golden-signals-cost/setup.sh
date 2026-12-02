. "$COURSE_ROOT/bin/lib.sh"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.2.0
ensure_edge_gateway
ensure_lgtm
h status lab102 -n lab-10-2 >/dev/null 2>&1 || h upgrade --install lab102 "$COURSE_ROOT/platform/charts/ai-gateway" -n lab-10-2 --create-namespace \
  --set image.tag=1.2.0 --set route.enabled=true --set route.hostname=lab102.localhost \
  --set otel.endpoint=http://lgtm.observability.svc.cluster.local:4317 --set otel.serviceName=ai-gateway-lab102 --wait --timeout 3m >/dev/null
info "sending background traffic for live queries (bash traffic.sh sends more)…"
(cd "$WS" && bash traffic.sh >/dev/null 2>&1 &)
