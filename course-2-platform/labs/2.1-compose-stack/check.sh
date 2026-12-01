#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need docker curl jq
[ -f compose.yaml ] || bail "workspace/2.1/compose.yaml is missing"
DC="docker compose -p lab21 -f compose.yaml"

section "compose.yaml"
cfg=$($DC config --format json 2>/tmp/lab21-err) || bail "compose.yaml is not valid" "$(head -2 /tmp/lab21-err)"
jq -e '.services.qdrant' >/dev/null <<<"$cfg" && pass "qdrant service defined" || fail "no 'qdrant' service" "TODO 1"
jq -e '.services.lgtm' >/dev/null <<<"$cfg" && pass "lgtm service defined" || fail "no 'lgtm' service" "TODO 2"
if jq -e '.services.qdrant.volumes[]? | select(.type=="volume" and .target=="/qdrant/storage")' >/dev/null <<<"$cfg"; then
  pass "qdrant stores data in a named volume"
else fail "qdrant data is not in a named volume" "volumes: [ \"qdrant-data:/qdrant/storage\" ] plus a top-level 'volumes: { qdrant-data: }'"; fi
jq -e '.services.qdrant.healthcheck.test' >/dev/null <<<"$cfg" && pass "qdrant has a healthcheck" || fail "qdrant has no healthcheck" "Without it, 'service_healthy' cannot work."
if [ "$(jq -r '.services.gateway.depends_on.qdrant.condition // ""' <<<"$cfg")" = service_healthy ]; then
  pass "gateway waits for a healthy qdrant"
else fail "gateway does not wait for qdrant to be healthy" "depends_on: { qdrant: { condition: service_healthy } }"; fi

section "Running stack"
if ! $DC ps --status running --services 2>/dev/null | grep -qx gateway; then
  bail "the stack is not running" "docker compose -p lab21 -f workspace/2.1/compose.yaml up -d --build --wait"
fi
code=$(http_code http://localhost:8080/readyz)
[ "$code" = 200 ] && pass "gateway is ready (GET /readyz = 200)" || fail "GET http://localhost:8080/readyz returned $code" "curl -s localhost:8080/readyz shows which dependency fails"
up=$(http_body http://localhost:8080/v1/rag/documents -X POST -H 'content-type: application/json' \
  -d '{"documents":[{"id":"lab21","text":"Compose service names are DNS names on the project network"}]}')
ans=$(http_body http://localhost:8080/v1/rag/query -X POST -H 'content-type: application/json' -d '{"query":"compose dns names","top_k":1}')
if [ "$(jq -r '.matches[0].id // ""' <<<"$ans" 2>/dev/null)" = lab21 ]; then pass "RAG round trip works (gateway → qdrant)"; else fail "RAG query did not return the stored document" "upsert said: $up"; fi

section "Data survives 'down' + 'up'"
$DC down >/dev/null 2>&1 && $DC up -d --wait --wait-timeout 240 >/dev/null 2>&1
ans=$(http_body http://localhost:8080/v1/rag/query -X POST -H 'content-type: application/json' -d '{"query":"compose dns names","top_k":1}')
if [ "$(jq -r '.matches[0].id // ""' <<<"$ans" 2>/dev/null)" = lab21 ]; then pass "document still there after down/up (named volume)"; else fail "document lost after down/up" "Is /qdrant/storage on a named volume?"; fi

section "Telemetry reaches Grafana's stack"
for i in 1 2 3; do gw_chat http://localhost:8080 >/dev/null; done
net="lab21_default"
found=0
for i in $(seq 1 12); do
  n=$(docker run --rm --network "$net" curlimages/curl:8.23.0 -s -G http://lgtm:3200/api/search \
       --data-urlencode 'q={resource.service.name="ai-gateway-compose"}' 2>/dev/null | jq '.traces | length' 2>/dev/null)
  if [ "${n:-0}" -gt 0 ]; then found=1; break; fi; sleep 5
done
[ $found = 1 ] && pass "traces from ai-gateway-compose are in Tempo (open http://localhost:3000 → Explore → Tempo)" \
  || fail "no traces in Tempo yet" "Is OTEL_EXPORTER_OTLP_ENDPOINT=http://lgtm:4317 set and lgtm healthy? docker compose -p lab21 logs lgtm"
finish
