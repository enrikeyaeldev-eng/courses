#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
NS=lab-5-1; H="Host: lab51.localhost"; URL=http://127.0.0.1:8088/v1/chat/completions
wait_until 120 deployment_available $NS ai-gateway 2 || bail "deployment not ready" "kubectl apply -f workspace/5.1/gateway.yaml"
wait_until 30 sh -c "[ \"\$(curl -s -o /dev/null -w %{http_code} -H '$H' http://127.0.0.1:8088/healthz)\" = 200 ]" || bail "lab51.localhost:8088 does not reach the service" "kubectl -n $NS describe httproute ai-gateway"

section "Experiment 1: a 40-second model call through the edge"
code=$(curl -s -o /dev/null -w '%{http_code}' --max-time 90 -H "$H" -H 'content-type: application/json' -H 'X-Mock-Latency-Ms: 40000' -d "$(chat_json 'slow model')" "$URL")
[ "$code" = 200 ] && pass "40 s request completed (200)" || fail "40 s request returned $code" "504 from Traefik = the HTTPRoute timeout fired. TODO 1."

section "Experiment 2: a 25-second stream while the deployment rolls out"
words="one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen twenty"
out="$(mktemp)"
curl -sN --max-time 120 -H "$H" -H 'content-type: application/json' -H 'X-Mock-Latency-Ms: 0' -H 'X-Mock-Stream-Delay-Ms: 1000' \
  -d "{\"messages\":[{\"role\":\"user\",\"content\":\"$words\"}],\"stream\":true}" "$URL" > "$out" 2>/dev/null &
cpid=$!
sleep 4
k -n $NS rollout restart deploy/ai-gateway >/dev/null
info "rollout restarted while the stream was running…"
wait $cpid
if grep -q 'data: \[DONE\]' "$out"; then pass "the stream finished with [DONE] ($(grep -c '^data:' "$out") events) despite the rollout"; else
  fail "the stream was cut after $(grep -c '^data:' "$out") events" "The old pod was killed mid-stream. TODO 2: grace period > preStop + drain, and drain > your longest stream."
fi
rm -f "$out"
k -n $NS rollout status deploy/ai-gateway --timeout=180s >/dev/null 2>&1
section "Configuration"
t=$(k -n $NS get httproute ai-gateway -o jsonpath='{.spec.rules[0].timeouts.request}')
info "route timeout: ${t:-<implementation default>}"
finish
