. "$COURSE_ROOT/bin/lib.sh"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.0.0
bash "$COURSE_ROOT/platform/kind/cluster.sh" addons gateway
ensure_ns lab-4-4
k -n lab-4-4 create deployment ai-gateway --image=localhost:5001/ai-gateway:1.0.0 --port=8080 --replicas=2 --dry-run=client -o yaml | k apply -f - >/dev/null
k -n lab-4-4 expose deployment ai-gateway --port=80 --target-port=8080 --dry-run=client -o yaml | k apply -f - >/dev/null
echo "Deployed ai-gateway + Service (port 80) in lab-4-4. GatewayClass 'traefik' is installed."
