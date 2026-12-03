#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need helm jq
need_cluster
NS=lab-10-3; CH="$COURSE_ROOT/platform/charts/ai-gateway"; H='Host: lab103.localhost'
LOG="$PWD/.traffic.log"
traffic_start() { : > "$LOG"; ( while :; do curl -s -o /dev/null -w '%{http_code}\n' --max-time 5 -H "$H" http://127.0.0.1:8088/readyz >> "$LOG"; sleep 0.1; done ) & TPID=$!; }
traffic_stop() { kill "$TPID" 2>/dev/null; wait "$TPID" 2>/dev/null; TOTAL=$(wc -l < "$LOG" | tr -d ' '); BAD=$(grep -vc '^200$' "$LOG"); }
trap 'traffic_stop 2>/dev/null' EXIT

section "Step 1 — baseline 1.0.0"
h upgrade --install lab103 "$CH" -n $NS -f values-lab103.yaml --set image.tag=1.0.0 --wait --timeout 4m >/dev/null 2>&1 || bail "install with values-lab103.yaml failed" "helm upgrade --install lab103 \"\$COURSE_ROOT/platform/charts/ai-gateway\" -n $NS -f values-lab103.yaml"
wait_until 60 sh -c "[ \"\$(curl -s -o /dev/null -w %{http_code} -H '$H' http://127.0.0.1:8088/readyz)\" = 200 ]" || bail "lab103.localhost does not answer"
pass "1.0.0 is serving ($(k -n $NS get deploy -l app.kubernetes.io/instance=lab103 -o jsonpath='{.items[0].status.readyReplicas}') ready pods)"

section "Step 2 — upgrade to 1.1.0 under traffic"
traffic_start; sleep 2
h upgrade lab103 "$CH" -n $NS -f values-lab103.yaml --set image.tag=1.1.0 --wait --timeout 4m >/dev/null 2>&1
sleep 8; traffic_stop
[ "$BAD" = 0 ] && pass "0 failed of $TOTAL requests during the rollout" || fail "$BAD of $TOTAL requests failed during the rollout" "TODO 1–4: replicas, maxUnavailable 0 / maxSurge 1, minReadySeconds, preStop"

section "Step 3 — a node drain evicts pods"
pods=$(k -n $NS get pods -l app.kubernetes.io/instance=lab103 -o jsonpath='{range .items[*]}{.metadata.name}{" "}{end}')
codes=""
for p in $pods; do
  c=$(printf '{"apiVersion":"policy/v1","kind":"Eviction","metadata":{"name":"%s","namespace":"%s"}}' "$p" "$NS" \
      | k create --raw "/api/v1/namespaces/$NS/pods/$p/eviction" -f - 2>&1 | grep -Eo 'TooManyRequests|Cannot evict|429' | head -1)
  codes="$codes ${c:-evicted}"
done
case "$codes" in *evicted*TooManyRequests*|*evicted*Cannot*|*evicted*429*) pass "the PodDisruptionBudget allowed one eviction and refused the next ($codes)";;
  *) fail "evictions were not limited ($codes)" "TODO 5 — podDisruptionBudget.enabled: true, minAvailable: 2";; esac
wait_until 120 deployment_available $NS lab103-ai-gateway 3 || true

section "Step 4 — a bad release (its pods never become ready)"
traffic_start
h upgrade lab103 "$CH" -n $NS -f values-lab103.yaml --set image.tag=1.1.0 --set chaos.failReadiness=true --timeout 10s >/dev/null 2>&1
sleep 30
traffic_stop
[ "$BAD" = 0 ] && pass "the bad release served 0 errors ($TOTAL requests): old pods kept serving" || fail "$BAD of $TOTAL requests failed while the bad release rolled out" "maxUnavailable must be 0"

section "Step 5 — your rollback.sh"
traffic_start
bash rollback.sh >/dev/null 2>&1; rc=$?
sleep 3; traffic_stop
[ $rc = 0 ] && pass "rollback.sh succeeded" || fail "rollback.sh failed (exit $rc)" "TODO 6"
envs=$(k -n $NS get deploy lab103-ai-gateway -o jsonpath='{.spec.template.spec.containers[0].env[*].name}' 2>/dev/null)
case " $envs " in *Chaos__FailReadiness*) fail "the bad setting is still in the Deployment" "Roll back to the previous revision";; *) pass "the bad release is gone";; esac
wait_until 120 deployment_available $NS lab103-ai-gateway 3 && pass "3 ready pods on the last good revision" || fail "not all pods ready after the rollback"
[ "$BAD" = 0 ] && pass "0 errors during the rollback ($TOTAL requests)" || fail "$BAD errors during the rollback"
info "history: $(h history lab103 -n $NS -o json | jq -r '.[-3:][] | "rev \(.revision) \(.status) \(.description)"' | tr '\n' ';')"
finish
