. "$COURSE_ROOT/bin/lib.sh"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.0.0
ensure_gateway_image 1.1.0
ensure_edge_gateway
ensure_ns lab-6-2
# Revision 1: what "production" runs today.
h status lab62 -n lab-6-2 >/dev/null 2>&1 || h upgrade --install lab62 "$COURSE_ROOT/platform/charts/ai-gateway" -n lab-6-2 \
  --set image.tag=1.0.0 --set route.enabled=true --set route.hostname=lab62.localhost --wait --timeout 3m >/dev/null
