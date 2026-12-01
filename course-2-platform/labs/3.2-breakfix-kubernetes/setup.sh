. "$COURSE_ROOT/bin/lib.sh"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.0.0
k apply -f "$LAB_DIR/starter/broken.yaml" >/dev/null
echo "Applied three broken services to namespace lab-3-2. Start with: kubectl -n lab-3-2 get pods"
