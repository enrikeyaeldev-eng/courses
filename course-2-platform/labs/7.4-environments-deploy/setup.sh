. "$COURSE_ROOT/bin/lib.sh"
need git gitlab-ci-local rsync docker
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.0.0
ensure_edge_gateway
ci_repo_init
ci_lab74_files
