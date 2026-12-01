. "$COURSE_ROOT/bin/lib.sh"
need "$TF"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.0.0
ensure_gateway_image 1.1.0
ensure_edge_gateway
ws_chart
