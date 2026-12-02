#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
tags() { k -n ollama exec ollama-0 -- ollama list 2>/dev/null; }

section "The model server"
wait_until 120 sh -c "[ \"\$(kubectl --context $KCTX -n ollama get pod ollama-0 -o jsonpath='{.status.containerStatuses[0].ready}' 2>/dev/null)\" = true ]" \
  && pass "ollama-0 is ready" || bail "ollama-0 is not ready" "kubectl apply -f ollama.yaml; kubectl -n ollama describe pod ollama-0"
[ "$(k -n ollama get pvc models-ollama-0 -o jsonpath='{.status.phase}' 2>/dev/null)" = Bound ] && pass "model volume models-ollama-0 is Bound" || fail "no Bound PVC models-ollama-0" "TODO 2 and 3"
lim=$(k -n ollama get sts ollama -o jsonpath='{.spec.template.spec.containers[0].resources.limits.memory}' 2>/dev/null)
[ -n "$lim" ] && pass "memory limit $lim" || fail "no memory limit on ollama" "TODO 1 — a model server without a limit can take the whole node down"
wait_until 900 sh -c "kubectl --context $KCTX -n ollama exec ollama-0 -- ollama list 2>/dev/null | grep -q 'qwen2.5:0.5b'" \
  && pass "qwen2.5:0.5b is downloaded" || bail "qwen2.5:0.5b is not in 'ollama list'" "TODO 4 — kubectl -n ollama logs job/pull-model"

section "The model survives a restart (no second download)"
k -n ollama delete pod ollama-0 --wait=true >/dev/null 2>&1
wait_until 180 sh -c "kubectl --context $KCTX -n ollama exec ollama-0 -- ollama list 2>/dev/null | grep -q 'qwen2.5:0.5b'" \
  && pass "after deleting the pod, the model is still there" || fail "the model is gone after a restart" "Models must live on the volume at /root/.ollama"

section "The gateway uses it"
# After the pod restart above, 'ollama list' answers before the readiness probe has passed, and until then the
# Service has no endpoint: the gateway's call is refused. Wait for a ready endpoint first.
wait_until 90 sh -c "kubectl --context $KCTX -n ollama get endpointslices -l kubernetes.io/service-name=ollama -o jsonpath='{.items[*].endpoints[?(@.conditions.ready==true)].addresses[0]}' | grep -q ." || true
v=$(HTTP_TIMEOUT=20 http_body http://127.0.0.1:8088/version -H 'Host: lab53.localhost')
[ "$(printf '%s' "$v" | jq -r .provider 2>/dev/null)" = ollama ] && pass "gateway provider: ollama" || fail "gateway provider is not ollama ($v)" "TODO 5 and 6, then helm upgrade"
r=$(curl -s --max-time 240 -H 'Host: lab53.localhost' -H 'content-type: application/json' -d "$(chat_json "Reply with one word: hello")" http://127.0.0.1:8088/v1/chat/completions)
txt=$(printf '%s' "$r" | jq -r '.choices[0].message.content // empty' 2>/dev/null)
[ -n "$txt" ] && case "$txt" in "[mock]"*) false;; esac && pass "a real model answered: \"$(printf '%s' "$txt" | head -c 60)\"" || fail "no real answer (${r:0:120})" "The first answer can take a minute on CPU (the model loads)"
finish
