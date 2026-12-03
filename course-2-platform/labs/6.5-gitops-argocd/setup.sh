. "$COURSE_ROOT/bin/lib.sh"
need helm
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.0.0
ensure_edge_gateway
info "publishing the chart as an OCI artifact: oci://localhost:5001/charts/ai-gateway"
tmp=$(mktemp -d); helm package -d "$tmp" "$COURSE_ROOT/platform/charts/ai-gateway" >/dev/null
helm push "$tmp"/ai-gateway-*.tgz oci://localhost:5001/charts --plain-http >/dev/null; rm -rf "$tmp"
if ! h status argocd -n argocd >/dev/null 2>&1; then
  info "installing Argo CD (chart 10.20.2 = Argo CD v3.6.3, ~2 min, ~700 MB RAM)…"
  h repo add argo https://argoproj.github.io/argo-helm >/dev/null 2>&1 || true
  h upgrade --install argocd argo/argo-cd --version 10.20.2 -n argocd --create-namespace \
    --set dex.enabled=false --set notifications.enabled=false --set applicationSet.replicas=0 \
    --set 'configs.params.server\.insecure=true' --wait --timeout 6m >/dev/null
fi
info "UI: kubectl -n argocd port-forward svc/argocd-server 8443:80  → http://localhost:8443"
info "    user admin, password: kubectl -n argocd get secret argocd-initial-admin-secret -o jsonpath='{.data.password}' | base64 -d"
