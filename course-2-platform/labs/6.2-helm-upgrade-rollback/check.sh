#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need helm jq
need_cluster
NS=lab-6-2

section "Your files"
f=values-lab62.yaml
vals=$(helm template x "$COURSE_ROOT/platform/charts/ai-gateway" -f "$f" 2>/dev/null | kubectl create --dry-run=client -o json -f - 2>/dev/null | jq -s '[.[] | if .kind=="List" then .items[] else . end]' 2>/dev/null)
[ -n "$vals" ] || bail "$f does not render with the chart" "helm template x \$COURSE_ROOT/platform/charts/ai-gateway -f $f"
[ "$(printf '%s' "$vals" | jq -r '[.[]|select(.kind=="Deployment")][0].spec.template.spec.containers[0].image')" = localhost:5001/ai-gateway:1.1.0 ] \
  && pass "$f sets image 1.1.0" || fail "$f does not set image.tag 1.1.0" "TODO 1"
[ "$(printf '%s' "$vals" | jq -r '[.[]|select(.kind=="HTTPRoute")][0].spec.hostnames[0] // ""')" = lab62.localhost ] \
  && pass "$f keeps the route" || fail "$f drops the route (an upgrade with -f replaces --set values from revision 1)" "TODO 1 — route.enabled and route.hostname"
[ "$(printf '%s' "$vals" | jq '[.[]|select(.kind=="PodDisruptionBudget")]|length')" = 1 ] \
  && pass "$f enables the PodDisruptionBudget" || fail "no PodDisruptionBudget" "TODO 1 — podDisruptionBudget.enabled: true"
file_has steps.sh '^[^#]*(--dry-run|kubectl[^#]*diff|helm[^#]*diff)' && pass "step 1 previews the change" || fail "steps.sh has no preview (dry-run or diff) command" "Step 1"
file_has steps.sh '^[^#]*helm[^#]*test' && pass "step 3 runs helm test" || fail "steps.sh does not run helm test" "Step 3"

section "Release history (helm history lab62 -n $NS)"
hist=$(h history lab62 -n $NS -o json 2>/dev/null)
[ -n "$hist" ] || bail "release lab62 not found" "course reset 6.2 && course start 6.2"
n=$(printf '%s' "$hist" | jq length)
info "$(printf '%s' "$hist" | jq -r '.[] | "rev \(.revision)  \(.status)  \(.description)"' | tr '\n' ';' | sed 's/;/ | /g')"
printf '%s' "$hist" | jq -e '[.[]|select(.status=="failed")]|length > 0' >/dev/null \
  && pass "a failed upgrade is recorded" || fail "no failed revision in the history" "Run step 4 (the bad release)."
printf '%s' "$hist" | jq -e '.[-1] | (.status=="deployed") and (.description|test("^Rollback"))' >/dev/null \
  && pass "Helm rolled the bad release back by itself (latest revision: $(printf '%s' "$hist" | jq -r '.[-1].description'))" \
  || fail "the latest revision is not an automatic rollback" "Step 4 needs --rollback-on-failure and a --timeout (e.g. 60s)."
[ "$n" -ge 4 ] && pass "$n revisions: install → upgrade → failed → rollback" || fail "only $n revisions" "Expected at least 4."

section "What runs now"
img=$(k -n $NS get deploy -l app.kubernetes.io/instance=lab62 -o jsonpath='{.items[0].spec.template.spec.containers[0].image}' 2>/dev/null)
[ "$img" = localhost:5001/ai-gateway:1.1.0 ] && pass "live image is 1.1.0 (the last good revision)" || fail "live image is ${img:-none}" "The rollback should land on your 1.1.0 upgrade."
wait_until 60 sh -c "curl -s -H 'Host: lab62.localhost' http://127.0.0.1:8088/version | grep -q '\"1.1.0\"'" \
  && pass "lab62.localhost/version says 1.1.0" || fail "lab62.localhost/version does not report 1.1.0" "curl -H 'Host: lab62.localhost' http://127.0.0.1:8088/version"
[ "$(k -n $NS get pdb -l app.kubernetes.io/instance=lab62 -o name 2>/dev/null | wc -l | tr -d ' ')" -ge 1 ] && pass "PodDisruptionBudget exists" || fail "no PodDisruptionBudget in $NS"
check "helm test lab62 passes" "helm test lab62 -n $NS --logs" h test lab62 -n $NS --timeout 2m
finish
