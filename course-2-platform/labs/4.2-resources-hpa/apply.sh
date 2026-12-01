. "$COURSE_ROOT/bin/lib.sh"; k apply -f . && k -n lab-4-2 rollout status deploy/ai-gateway --timeout=120s
