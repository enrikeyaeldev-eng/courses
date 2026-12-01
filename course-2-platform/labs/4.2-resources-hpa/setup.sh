. "$COURSE_ROOT/bin/lib.sh"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.0.0
bash "$COURSE_ROOT/platform/kind/cluster.sh" addons metrics-server
ensure_ns lab-4-2
