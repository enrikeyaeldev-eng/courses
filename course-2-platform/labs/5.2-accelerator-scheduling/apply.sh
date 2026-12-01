. "$COURSE_ROOT/bin/lib.sh"; k apply -f inference.yaml && { k -n lab-5-2 rollout status deploy/inference --timeout=60s || true; }
