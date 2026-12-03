. "$COURSE_ROOT/bin/lib.sh"
need "$TF"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_ns tf-state
