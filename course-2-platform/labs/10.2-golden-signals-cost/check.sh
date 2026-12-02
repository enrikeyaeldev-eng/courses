#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need docker jq helm
PROMTOOL_IMAGE=prom/prometheus:v3.15.1
pt() { local dir="$1"; shift; drun -v "$dir:/r" -w /r --entrypoint promtool "$PROMTOOL_IMAGE" "$@"; }
R="$PWD/rules"
[ -f "$R/gateway-rules.yaml" ] || bail "missing rules/gateway-rules.yaml" "course start 10.2"

section "Your rules"
out=$(pt "$R" check rules gateway-rules.yaml 2>&1) && pass "promtool check rules: valid" || bail "promtool check rules failed: $(printf '%s' "$out" | grep -m1 -i 'err')" "Run the validate command at the top of the file"
rules=$(yaml2json "$R/gateway-rules.yaml")
for r in gateway:errors:ratio5m gateway:latency_seconds:p95_5m gateway:cost_usd:per_hour; do
  printf '%s' "$rules" | jq -e --arg r "$r" '[.groups[].rules[] | select(.record==$r)] | length == 1' >/dev/null && pass "recording rule $r" || fail "no recording rule $r" "TODO 1–3"
done
for a in GatewayCostBurn GatewayHighErrorRate; do
  printf '%s' "$rules" | jq -e --arg a "$a" '[.groups[].rules[] | select(.alert==$a)] | length == 1' >/dev/null && pass "alert $a" || fail "no alert $a" "TODO 4–5"
done

section "Your tests (promtool test rules)"
t=$(yaml2json "$R/gateway-rules.test.yaml")
nfire=$(printf '%s' "$t" | jq '[.tests[].alert_rule_test[]? | select(.alertname=="GatewayCostBurn" and ((.exp_alerts // [])|length) > 0)] | length')
nquiet=$(printf '%s' "$t" | jq '[.tests[].alert_rule_test[]? | select(.alertname=="GatewayCostBurn" and ((.exp_alerts // [])|length) == 0)] | length')
[ "${nfire:-0}" -ge 1 ] && [ "${nquiet:-0}" -ge 1 ] && pass "GatewayCostBurn is tested both firing and quiet" || fail "need one firing and one quiet test case for GatewayCostBurn (found $nfire firing, $nquiet quiet)" "TODO 6"
out=$(pt "$R" test rules gateway-rules.test.yaml 2>&1) && pass "your tests pass" || fail "your tests fail: $(printf '%s' "$out" | grep -m2 -iE 'FAILED|error|exp:' | tr '\n' ' ' | cut -c1-200)" "Run the unit test command at the top of the rules file"

section "The checker's tests (do the rules mean the right thing?)"
tmp=$(mktemp -d); chmod 755 "$tmp"   # promtool runs as nobody in its container
printf '%s' "$rules" | jq '.groups[].rules[] |= del(.annotations)' > "$tmp/gateway-rules.yaml"
cp "$(dirname "$0")/hidden/semantics.test.yaml" "$tmp/" 2>/dev/null || cp "$LAB_DIR/hidden/semantics.test.yaml" "$tmp/"
chmod a+r "$tmp"/*
out=$(pt "$tmp" test rules semantics.test.yaml 2>&1) && pass "error ratio, p95, cost per hour and both alerts behave correctly on known data" \
  || fail "the rules give wrong results on known data" "$(printf '%s' "$out" | grep -m3 -E 'expr:|exp:|got:|alertname' | tr -s ' ' | tr '\n' ' ' | cut -c1-260)"
rm -rf "$tmp"

section "Live: your queries on real data (in-cluster Prometheus)"
if cluster_running && k -n observability get deploy lgtm >/dev/null 2>&1; then
  for r in gateway:errors:ratio5m gateway:latency_seconds:p95_5m gateway:cost_usd:per_hour; do
    expr=$(printf '%s' "$rules" | jq -r --arg r "$r" '.groups[].rules[] | select(.record==$r) | .expr')
    [ -n "$expr" ] || continue
    v=$(prom_query "$expr" | jq -r '[.[] | select(.metric.service_name=="ai-gateway-lab102")][0].value[1] // empty')
    [ -n "$v" ] && pass "$r for ai-gateway-lab102 = $v" || fail "$r returns nothing for ai-gateway-lab102" "bash traffic.sh, wait a minute, try the query in Grafana → Explore → Prometheus"
  done
else info "cluster or observability stack not running — skipping live queries (course start 10.2 sets them up)"; fi
finish
