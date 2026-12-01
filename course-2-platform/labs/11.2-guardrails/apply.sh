. "$COURSE_ROOT/bin/lib.sh"
k apply --server-side -f image-policy.yaml >/dev/null 2>&1 || true
k apply -f ai-generated/ 2>/dev/null; true
