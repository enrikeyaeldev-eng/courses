#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need helm jq
need_cluster
NS=lab-10-1; SVC=ai-gateway-lab101
k -n observability get deploy lgtm >/dev/null 2>&1 || bail "the observability stack is not installed" "course cluster addons observability"

section "Release lab101 exports telemetry"
st=$(h status lab101 -n $NS -o json 2>/dev/null | jq -r '.info.status // empty')
[ "$st" = deployed ] || bail "release lab101 not deployed" "helm upgrade --install lab101 \"\$COURSE_ROOT/platform/charts/ai-gateway\" -n $NS --create-namespace -f values-lab101.yaml"
pass "release lab101 deployed"
env=$(k -n $NS get deploy -l app.kubernetes.io/instance=lab101 -o json | jq -r '.items[0].spec.template.spec.containers[0].env[] | "\(.name)=\(.value)"')
ep=$(printf '%s\n' "$env" | sed -n 's/^OTEL_EXPORTER_OTLP_ENDPOINT=//p')
case "$ep" in http://lgtm.observability*:4317) pass "OTLP endpoint: $ep";; *) fail "OTLP endpoint is '${ep:-unset}'" "TODO 1 — http://lgtm.observability.svc.cluster.local:4317";; esac
printf '%s\n' "$env" | grep -qx "OTEL_SERVICE_NAME=$SVC" && pass "service name: $SVC" || fail "OTEL_SERVICE_NAME is not $SVC" "TODO 2"

section "Data arrived (Prometheus and Tempo inside the cluster)"
r='[]'
for _ in $(seq 1 12); do
  r=$(prom_query "sum(gateway_llm_requests_total{service_name=\"$SVC\"})")
  [ "$(printf '%s' "$r" | jq 'length')" -gt 0 ] && break
  bash traffic.sh >/dev/null 2>&1; sleep 10
done
n=$(printf '%s' "$r" | jq -r '.[0].value[1] // 0')
awk -v n="$n" 'BEGIN{exit !(n>0)}' && pass "Prometheus has gateway_llm_requests_total for $SVC ($n requests)" || fail "no metrics for $SVC in Prometheus yet" "Run bash traffic.sh, wait ~30 s (metrics are exported every 15–60 s)"
e=$(prom_query "sum(gateway_llm_requests_total{service_name=\"$SVC\",outcome=\"error\"})" | jq -r '.[0].value[1] // 0')
awk -v n="$e" 'BEGIN{exit !(n>0)}' && pass "failed requests are counted separately (outcome=\"error\": $e)" || fail "no outcome=\"error\" series yet" "traffic.sh sends a few failing requests — run it again"

section "Your trace"
id=$(grep -Eo '[0-9a-f]{32}' trace-id.txt | head -1)
[ -n "$id" ] || bail "trace-id.txt has no 32-character trace ID" "Grafana → Explore → Tempo → Search (Service name $SVC, Status error)"
t=$(tempo_get "/api/traces/$id")
svc=$(printf '%s' "$t" | jq -r '[.. | objects | select(.key? == "service.name") | .value.stringValue] | first // empty' 2>/dev/null)
[ "$svc" = "$SVC" ] && pass "trace $id exists in Tempo and belongs to $SVC" || fail "trace $id not found in Tempo for $SVC" "Copy the Trace ID from the search result"
printf '%s' "$t" | jq -e '[.. | objects | select(.code? == 2 or .code? == "STATUS_CODE_ERROR")] | length > 0' >/dev/null 2>&1 \
  && pass "…and it is a failed request (span status ERROR)" || fail "that trace is not an error trace" "Filter by Status = error"
printf '%s' "$t" | jq -e '[.. | objects | select(.key? == "gen_ai.request.model")] | length > 0' >/dev/null 2>&1 \
  && pass "the span carries gen_ai.* attributes (model, tokens)" || info "no gen_ai.request.model attribute found on the trace"
finish
