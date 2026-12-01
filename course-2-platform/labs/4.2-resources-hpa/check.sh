#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
NS=lab-4-2
spec=$(k -n $NS get deploy ai-gateway -o json 2>/dev/null) || bail "deployment not found" "kubectl apply -f workspace/4.2/"
r='.spec.template.spec.containers[0].resources'
section "Resources"
cpu=$(jq -r "$r.requests.cpu // \"\"" <<<"$spec"); mem=$(jq -r "$r.requests.memory // \"\"" <<<"$spec"); lim=$(jq -r "$r.limits.memory // \"\"" <<<"$spec")
[ -n "$cpu" ] && pass "CPU request $cpu" || fail "no CPU request" "Without it the scheduler cannot plan and the HPA cannot compute a percentage."
[ -n "$mem" ] && pass "memory request $mem" || fail "no memory request"
[ -n "$lim" ] && pass "memory limit $lim" || fail "no memory limit" "A leak in one pod could take the node's memory."
cl=$(jq -r "$r.limits.cpu // \"\"" <<<"$spec")
[ -z "$cl" ] && pass "no CPU limit (avoids throttling latency-sensitive requests)" || info "CPU limit $cl set — allowed, but read the lesson on throttling"
qos=$(k -n $NS get pods -l app.kubernetes.io/name=ai-gateway -o jsonpath='{.items[0].status.qosClass}' 2>/dev/null)
info "pod QoS class: $qos"
section "Autoscaler"
hpa=$(k -n $NS get hpa ai-gateway -o json 2>/dev/null) || bail "HPA ai-gateway not found" "TODO 2: kubectl apply -f workspace/4.2/hpa.yaml"
[ "$(jq -r '.spec.scaleTargetRef.name' <<<"$hpa")" = ai-gateway ] && pass "HPA targets deployment ai-gateway" || fail "HPA targets something else"
min=$(jq -r '.spec.minReplicas // 1' <<<"$hpa"); max=$(jq -r '.spec.maxReplicas' <<<"$hpa")
{ [ "$min" -ge 2 ] && [ "$max" -ge 4 ]; } && pass "replicas $min–$max" || fail "replicas $min–$max" "min 2 (survive one pod loss), max 5"
t=$(jq -r '.spec.metrics[]? | select(.resource.name=="cpu") | .resource.target.averageUtilization' <<<"$hpa")
[ -n "$t" ] && pass "CPU target ${t}%" || fail "no CPU utilisation target"
if wait_until 150 sh -c "kubectl --context $KCTX -n $NS get hpa ai-gateway -o jsonpath='{.status.currentMetrics[0].resource.current.averageUtilization}' | grep -q '[0-9]'"; then
  now=$(k -n $NS get hpa ai-gateway -o jsonpath='{.status.currentMetrics[0].resource.current.averageUtilization}')
  pass "HPA receives live metrics (current CPU ${now}% of request)"
else
  fail "HPA has no current metrics" "kubectl -n $NS describe hpa ai-gateway — 'missing request for cpu' means TODO 1; metrics-server needs ~1 min after pods start"
fi
finish
