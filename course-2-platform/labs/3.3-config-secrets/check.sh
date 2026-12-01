#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
NS=lab-3-3
section "Configuration objects"
k -n $NS get configmap gateway-config >/dev/null 2>&1 && pass "ConfigMap gateway-config exists" || fail "ConfigMap gateway-config not found" "TODO 1"
for key in Gateway__DefaultModel Mock__LatencyMs Mock__StreamDelayMs; do
  v=$(k -n $NS get configmap gateway-config -o jsonpath="{.data.$key}" 2>/dev/null)
  [ -n "$v" ] && pass "ConfigMap has $key=$v" || fail "ConfigMap is missing $key"
done
k -n $NS get secret gateway-api-key -o jsonpath='{.data.api-key}' >/dev/null 2>&1 && pass "Secret gateway-api-key exists" || fail "Secret gateway-api-key (key api-key) not found" "TODO 2"
section "Deployment wiring"
spec=$(k -n $NS get deploy ai-gateway -o json 2>/dev/null) || bail "deployment ai-gateway not found" "kubectl apply -f workspace/3.3/"
jq -e '.spec.template.spec.containers[0].envFrom[]? | select(.configMapRef.name=="gateway-config")' >/dev/null <<<"$spec" \
  && pass "envFrom loads gateway-config" || fail "the container does not use envFrom: configMapRef gateway-config" "TODO 3"
jq -e '.spec.template.spec.containers[0].env[]? | select(.name=="Gateway__ApiKey" and .valueFrom.secretKeyRef.name=="gateway-api-key")' >/dev/null <<<"$spec" \
  && pass "Gateway__ApiKey comes from the Secret" || fail "Gateway__ApiKey is not read from the Secret" "env: - name: Gateway__ApiKey  valueFrom: secretKeyRef: {name: gateway-api-key, key: api-key}"
if jq -e '.spec.template.spec.containers[0].env[]? | select(.name=="Gateway__ApiKey" and has("value"))' >/dev/null <<<"$spec" || grep -rqs 'sk-local-123' . ; then
  fail "a literal API key is still in the manifest" "Secrets go in a Secret (or a secret manager), never in the Deployment or in Git."
else pass "no literal API key in the Deployment or workspace files"; fi
section "Behaviour"
wait_until 60 deployment_available $NS ai-gateway 1 || bail "deployment not ready" "kubectl -n $NS describe pod -l app.kubernetes.io/name=ai-gateway"
key=$(k -n $NS get secret gateway-api-key -o jsonpath='{.data.api-key}' | base64 -d 2>/dev/null)
port_forward $NS svc/ai-gateway 80
c1=$(gw_chat "http://127.0.0.1:$PF_PORT")
c2=$(gw_chat "http://127.0.0.1:$PF_PORT" -H "Authorization: Bearer $key")
stop_port_forward
[ "$c1" = 401 ] && pass "request without the key is rejected (401)" || fail "request without key returned $c1 (expected 401)" "Is Gateway__ApiKey reaching the container? kubectl -n $NS exec deploy/ai-gateway -- printenv won't work (chiseled image has no shell) — use: kubectl -n $NS get deploy ai-gateway -o yaml"
[ "$c2" = 200 ] && pass "request with the key from the Secret succeeds (200)" || fail "request with the key returned $c2"
finish
