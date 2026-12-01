#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need "$TF" jq
need_cluster
info "using: $TF ($($TF version | head -1))   — set TF=tofu to use OpenTofu"

section "Configuration"
[ -d .terraform ] || bail "not initialised" "Run: $TF init"
check "$TF fmt -check (formatting)" "Run: $TF fmt" $TF fmt -check
$TF validate -no-color >/tmp/tf-validate.$$ 2>&1 && pass "$TF validate" || fail "$TF validate failed: $(grep -m1 Error /tmp/tf-validate.$$)" "Run: $TF validate"
rm -f /tmp/tf-validate.$$

section "State (what $TF believes exists)"
st=$($TF state list 2>/dev/null)
for r in kubernetes_namespace_v1.lab kubernetes_config_map_v1.gateway kubernetes_deployment_v1.gateway kubernetes_service_v1.gateway; do
  printf '%s\n' "$st" | grep -qx "$r" && pass "$r is managed" || fail "$r is not in state" "TODO in main.tf, then $TF apply"
done
out=$($TF output -raw service_dns 2>/dev/null)
[ "$out" = ai-gateway.lab-8-1.svc.cluster.local ] && pass "output service_dns = $out" || fail "output service_dns is '${out:-missing}'" "TODO 3 (then $TF apply)"
grep -q 'svc.cluster.local' outputs.tf && ! grep -Eq '"ai-gateway\.lab-8-1' outputs.tf && pass "the output is built from attributes" || fail "service_dns should reference resource attributes, not a literal" "TODO 3"

section "Reality matches the code"
$TF plan -input=false -detailed-exitcode -no-color >/dev/null 2>&1; rc=$?
[ $rc = 0 ] && pass "$TF plan: no changes (code = state = cluster)" || fail "$TF plan wants changes (exit $rc)" "Run $TF plan and read it; then $TF apply"
wait_until 90 deployment_available lab-8-1 ai-gateway 2 && pass "2 gateway pods ready" || fail "deployment not ready" "kubectl -n lab-8-1 describe deploy ai-gateway"
[ "$(k -n lab-8-1 get endpointslices -l kubernetes.io/service-name=ai-gateway -o jsonpath='{range .items[*].endpoints[*]}{.addresses[0]}{" "}{end}' | wc -w | tr -d ' ')" -ge 2 ] \
  && pass "the Service has 2 endpoints (selector matches)" || fail "the Service has no endpoints" "selector must match the pod labels"
finish
