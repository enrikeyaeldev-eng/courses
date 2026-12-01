. "$COURSE_ROOT/bin/lib.sh"
k apply -f namespace.yaml && k apply -f . && k -n lab-3-1 rollout status deploy/ai-gateway --timeout=120s
