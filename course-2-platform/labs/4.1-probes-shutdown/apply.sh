. "$COURSE_ROOT/bin/lib.sh"; k apply -f deployment.yaml && k -n lab-4-1 rollout status deploy/ai-gateway --timeout=150s
