#!/usr/bin/env bash
# check-gateway.sh — does a running gateway serve what all three courses consume?
#
#   evaluation/conformance/check-gateway.sh http://127.0.0.1:8080 <api-key>
#
# Read-only: sends a few GET probes and two short chat requests. Needs curl and jq.
# Each line names the course(s) that need the item, so a failure says what will break.
# Exit code: 0 if every REQUIRED item passes, 1 otherwise. ADVISORY items never fail the run.
# The checklist this implements is in evaluation/final-review.md, "Capstone conformance checklist".
set -u
BASE="${1:?usage: check-gateway.sh <base-url> <api-key>}"; BASE="${BASE%/}"
KEY="${2:?usage: check-gateway.sh <base-url> <api-key>}"
TMP="$(mktemp -d)"; trap 'rm -rf "$TMP"' EXIT
req=0; bad=0; adv=0
ok()   { printf '  \033[32mPASS\033[0m  %-44s %s\n' "$1" "$2"; }
no()   { if [ "$3" = req ]; then bad=$((bad+1)); printf '  \033[31mFAIL\033[0m  %-44s %s\n' "$1" "$2"; else adv=$((adv+1)); printf '  \033[33mWARN\033[0m  %-44s %s\n' "$1" "$2"; fi; }
code() { curl -s -m 180 -o "$TMP/body" -w '%{http_code}' "$@" 2>/dev/null || echo 000; }
chat='{"model":"default","messages":[{"role":"user","content":"Reply with the single word OK."}]}'

echo "Gateway conformance: $BASE"
echo "Health"
for p in /healthz /readyz /health/live /health/ready; do
  c=$(code "$BASE$p")
  case $p in
    /healthz)       need="C2 default liveness probe · C3 course attack, CI"; lvl=req ;;
    /readyz)        need="C2 default readiness probe (chart values.yaml)"; lvl=req ;;
    /health/live)   need="C1 contract · C2 values-course1.yaml"; lvl=req ;;
    /health/ready)  need="C1 contract · C2 values-course1.yaml, gw_ready fallback"; lvl=req ;;
  esac
  [ "$c" = 200 ] && ok "GET $p → 200" "$need" || no "GET $p → $c (want 200)" "$need" $lvl
  [ $p = /healthz ] && [ "$c" = 200 ] && { jq -e '.model' "$TMP/body" >/dev/null 2>&1 && ok "/healthz JSON has .model" "C3 course attack reads it" || no "/healthz JSON has no .model" "C3 course attack reads it to label results" adv; }
done
echo "Auth"
c=$(code -X POST -H 'content-type: application/json' -d "$chat" "$BASE/v1/chat/completions")
[ "$c" = 404 ] && c=$(code -X POST -H 'content-type: application/json' -d "$chat" "$BASE/v1/chat")
[ "$c" = 401 ] && ok "chat without a key → 401" "C2 checkers (gw_chat), C2 12.1" || no "chat without a key → $c (want 401)" "C2 checkers, C2 12.1" req
echo "Chat"
c=$(code -X POST -H "Authorization: Bearer $KEY" -H 'content-type: application/json' -d "$chat" "$BASE/v1/chat/completions")
if [ "$c" = 200 ] && jq -e '.choices[0].message.content | strings' "$TMP/body" >/dev/null 2>&1; then
  ok "POST /v1/chat/completions (OpenAI shape)" "C2 labs, C3 promptfoo, C3 course attack"
else no "POST /v1/chat/completions → $c, OpenAI shape" "C2 labs (fallback exists), C3 promptfoo + attack (no fallback)" req; fi
if [ "$c" = 200 ]; then jq -e '.usage' "$TMP/body" >/dev/null 2>&1 && ok "response has .usage" "token/cost dashboards" || no "response has no .usage" "token/cost dashboards" adv; fi
c=$(code -X POST -H "Authorization: Bearer $KEY" -H 'content-type: application/json' -d "$chat" "$BASE/v1/chat")
[ "$c" = 200 ] && ok "POST /v1/chat (Course 1 shape)" "C1 contract and its graded labs" || no "POST /v1/chat → $c" "C1 contract only (C2/C3 do not need it)" adv
c=$(curl -s -m 180 -N -o "$TMP/sse" -w '%{http_code}' -H "Authorization: Bearer $KEY" -H 'content-type: application/json' \
      -d '{"model":"default","stream":true,"messages":[{"role":"user","content":"Count to three."}]}' "$BASE/v1/chat/completions" 2>/dev/null || echo 000)
[ "$c" = 200 ] && grep -q '^data: \[DONE\]' "$TMP/sse" && ok "stream:true → SSE ending in data: [DONE]" "C2 lab 5.1" || no "stream:true → $c, no data: [DONE]" "C2 lab 5.1 (streaming through the edge)" adv
echo
echo "Not checkable from outside the process — confirm by hand (see the checklist):"
echo "  · listens on 8080 in a container (ASPNETCORE_URLS=http://+:8080)        C2 chart"
echo "  · OTEL_EXPORTER_OTLP_ENDPOINT / OTEL_SERVICE_NAME honoured; counters gateway.tokens, gateway.cost   C2 M10, 12.1"
echo "  · readiness turns 503 on SIGTERM before shutdown                         C2 lab 4.1 (advisory)"
echo
if [ $bad -eq 0 ]; then echo "CONFORMS — $adv advisory warning(s)."; exit 0; else echo "DOES NOT CONFORM — $bad required item(s) failed, $adv advisory."; exit 1; fi
