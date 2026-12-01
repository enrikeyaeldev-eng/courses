. "$COURSE_ROOT/bin/lib.sh"
for e in dev prod; do k apply -k overlays/$e; done
for e in dev prod; do k -n lab-6-3-$e rollout status deploy/ai-gateway --timeout=180s; done
