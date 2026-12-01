. "$COURSE_ROOT/bin/lib.sh"
need git gitlab-ci-local rsync docker "$TF" helm
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_edge_gateway
ensure_lgtm
k apply --server-side -f "$COURSE_ROOT/platform/guardrails/policies.yaml" >/dev/null
ensure_ns tf-state
capstone_init
