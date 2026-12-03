. "$COURSE_ROOT/bin/lib.sh"
need git gitlab-ci-local rsync docker "$TF"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_edge_gateway
gp_init
