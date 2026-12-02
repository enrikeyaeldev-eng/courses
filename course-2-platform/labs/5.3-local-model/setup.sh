. "$COURSE_ROOT/bin/lib.sh"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.2.0
ensure_edge_gateway
info "Needs ~2 GB free RAM and a ~400 MB model download (once — that is the point of the volume)."
