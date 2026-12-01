. "$COURSE_ROOT/bin/lib.sh"; k apply -f gateway.yaml && k -n lab-5-1 rollout status deploy/ai-gateway --timeout=180s
