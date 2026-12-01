. "$COURSE_ROOT/bin/lib.sh"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.0.0
ensure_ns lab-5-2
bash "$COURSE_ROOT/platform/kind/fake-gpu.sh" on
