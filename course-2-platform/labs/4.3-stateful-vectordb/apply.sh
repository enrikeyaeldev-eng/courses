. "$COURSE_ROOT/bin/lib.sh"
# clusterIP and volumeClaimTemplates are immutable: if apply is rejected, recreate (as hint 2 says)
k apply -f qdrant.yaml -f gateway.yaml || { k -n lab-4-3 delete svc qdrant --wait; k -n lab-4-3 delete sts qdrant --wait; k apply -f qdrant.yaml -f gateway.yaml; }
k -n lab-4-3 rollout status statefulset/qdrant --timeout=180s; k -n lab-4-3 rollout status deploy/ai-gateway --timeout=120s
