. "$COURSE_ROOT/bin/lib.sh"; k apply -f broken.yaml && k -n lab-3-2 rollout status deploy --timeout=120s
