. "$COURSE_ROOT/bin/lib.sh"
[ -f fixed.yaml ] || exit 0
k apply -f fixed.yaml && k -n lab-10-4 rollout status deploy/ai-gateway --timeout=180s
