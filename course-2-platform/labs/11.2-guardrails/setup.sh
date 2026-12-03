. "$COURSE_ROOT/bin/lib.sh"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.0.0
k apply --server-side -f "$COURSE_ROOT/platform/guardrails/policies.yaml" >/dev/null
ensure_ns lab-11-2
k label ns lab-11-2 course.platform/guardrails=enforced --overwrite >/dev/null
