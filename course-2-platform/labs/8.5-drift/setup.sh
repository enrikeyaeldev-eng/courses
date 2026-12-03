. "$COURSE_ROOT/bin/lib.sh"
need "$TF"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.0.0
ensure_ns tf-state
info "applying the platform's Terraform (this is 'yesterday')…"
$TF -chdir="$WS" init -input=false >/dev/null && $TF -chdir="$WS" apply -input=false -auto-approve >/dev/null || exit 1
info "…and now someone changes the cluster by hand (this is 'last night')"
k -n lab-8-5 scale deploy/ai-gateway --replicas=3 >/dev/null
k -n lab-8-5 annotate deploy/ai-gateway course.platform/changed-by="on-call: traffic spike, scaled to 3" --overwrite >/dev/null
k label ns lab-8-5 cost-center- >/dev/null
