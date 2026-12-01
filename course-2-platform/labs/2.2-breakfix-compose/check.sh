#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need docker curl jq
DC="docker compose -p lab22 -f compose.yaml"
cfg=$($DC config --format json 2>/dev/null) || bail "compose.yaml is not valid"
section "Configuration"
url=$(jq -r '.services.gateway.environment.VectorStore__Url // ""' <<<"$cfg")
case "$url" in *localhost*|*127.0.0.1*) fail "VectorStore__Url still points at $url" "Inside a container, localhost is that container. What is qdrant's address on the Compose network?" ;; "") fail "VectorStore__Url is not set" ;; *) pass "VectorStore__Url=$url" ;; esac
tgt=$(jq -r '.services.gateway.ports[0].target // ""' <<<"$cfg")
[ "$tgt" = 8080 ] && pass "host port maps to container port 8080" || fail "host port maps to container port $tgt" "Look at 'Now listening on' in: docker compose -p lab22 logs gateway"
section "Behaviour"
$DC ps --status running --services 2>/dev/null | grep -qx gateway || bail "stack not running" "docker compose -p lab22 -f workspace/2.2/compose.yaml up -d --build"
wait_until 60 sh -c '[ "$(curl -s -o /dev/null -w %{http_code} http://localhost:8080/readyz)" = 200 ]' \
  && pass "GET /readyz = 200" || fail "gateway is not ready" "curl -s localhost:8080/readyz"
http_body http://localhost:8080/v1/rag/documents -X POST -H 'content-type: application/json' -d '{"documents":[{"id":"lab22","text":"fixed compose networking"}]}' >/dev/null
ans=$(http_body http://localhost:8080/v1/rag/query -X POST -H 'content-type: application/json' -d '{"query":"compose networking","top_k":1}')
[ "$(jq -r '.matches[0].id // ""' <<<"$ans" 2>/dev/null)" = lab22 ] && pass "RAG works end to end" || fail "RAG query failed" "$ans"
section "Diagnosis"
if [ -f diagnosis.md ] && ! grep -q '<[A-Z]' diagnosis.md; then pass "diagnosis.md filled in"; else fail "diagnosis.md still has placeholders"; fi
finish
