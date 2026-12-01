. "$COURSE_ROOT/bin/lib.sh"
[ -f create-secret.sh ] && bash create-secret.sh
k apply -f . && k -n lab-3-3 rollout status deploy/ai-gateway --timeout=120s
