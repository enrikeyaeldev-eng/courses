#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need git gitlab-ci-local rsync docker jq helm
need_cluster
capstone_init "$PWD"
KEY=$(capstone_key); H='Host: capstone.localhost'; B=http://127.0.0.1:8088; SVC=ai-gateway-capstone

section "1. Pipeline definition"
p=$(ci_preview)
[ -n "$p" ] || bail "the pipeline does not parse" "gitlab-ci-local --preview"
q() { printf '%s' "$p" | jq -r "$1" 2>/dev/null; }
for j in unit-tests build-image scan-image infra deploy smoke; do
  [ "$(q "has(\"$j\")")" = true ] && pass "job $j" || fail "no job $j" "REQUIREMENTS.md"
done
[ "$(q '.["unit-tests"].artifacts.reports.junit | if type=="array" then .[0] else . end')" != null ] && pass "unit tests publish a JUnit report" || fail "unit-tests has no JUnit report"
q '.["scan-image"].script | join(" ")' | grep -q -- '--exit-code 1' && pass "the scan is a gate (--exit-code 1)" || fail "the scan does not fail the pipeline"
[ "$(q '[.deploy.rules[]? | select(.when=="manual")] | length')" -ge 1 ] && pass "deploy has a manual gate" || fail "deploy is not manual"
[ "$(q '.deploy.environment | if type=="string" then . else .name end')" = production ] && pass "deploy targets environment production" || fail "deploy has no environment production"
[ -n "$(q '.deploy.resource_group // empty')" ] && pass "deploy uses a resource_group" || fail "deploy has no resource_group"
q '.deploy.script | join(" ")' | grep -q 'digest' && pass "deploy pins the image by digest" || fail "deploy does not use image.digest" "Pass IMAGE_DIGEST from build-image (dotenv)"
q '.deploy.script | join(" ")' | grep -Eq -- '--rollback-on-failure|--atomic' && pass "deploy rolls back automatically on failure" || fail "deploy has no --rollback-on-failure"
if git ls-files -z | xargs -0 grep -l -F "$KEY" 2>/dev/null | grep -q .; then fail "the API key appears in a file tracked by Git" "Use the GATEWAY_API_KEY variable"; else pass "no API key in tracked files"; fi

section "2. Infrastructure (Terraform state in the cluster)"
k -n tf-state get secret tfstate-default-capstone >/dev/null 2>&1 && pass "state in Secret tf-state/tfstate-default-capstone" || fail "no kubernetes-backend state named capstone" "backend \"kubernetes\" { secret_suffix = \"capstone\" … }"
[ "$(k get ns capstone -o jsonpath='{.metadata.labels.course\.platform/guardrails}' 2>/dev/null)" = enforced ] && pass "namespace capstone enforces the guardrails" || fail "namespace capstone missing or not labelled guardrails=enforced"
qt=$(k -n capstone get resourcequota -o json 2>/dev/null | jq -r '.items[0].spec.hard | "\(.["requests.cpu"]) \(.["requests.memory"])"')
[ "$qt" = "2 2Gi" ] && pass "ResourceQuota: 2 CPU, 2Gi requested" || fail "ResourceQuota is '${qt:-missing}'" "requests.cpu = 2, requests.memory = 2Gi"
[ "$(k -n capstone get secret gateway-api-key -o jsonpath='{.data.api-key}' 2>/dev/null | base64 -d 2>/dev/null)" = "$KEY" ] && pass "Secret gateway-api-key holds the CI variable's value" || fail "Secret gateway-api-key missing or not from GATEWAY_API_KEY"

section "3. Running service"
[ "$(h status capstone -n capstone -o json 2>/dev/null | jq -r '.info.status // empty')" = deployed ] && pass "Helm release capstone deployed" || bail "release capstone not deployed" "gitlab-ci-local --manual deploy"
img=$(k -n capstone get deploy capstone-ai-gateway -o jsonpath='{.spec.template.spec.containers[0].image}' 2>/dev/null)
case "$img" in localhost:5001/capstone/ai-gateway@sha256:*) pass "runs by digest: ${img##*@}";; *) fail "image is '$img' (expected localhost:5001/capstone/ai-gateway@sha256:…)";; esac
dg=$(k -n capstone get deploy capstone-ai-gateway -o jsonpath='{.spec.template.spec.containers[0].image}' | sed 's/.*@//')
tags=$(curl -s "http://${REGISTRY}/v2/capstone/ai-gateway/tags/list" | jq -r '.tags[]?' 2>/dev/null)
found=""; for t in $tags; do [ "$(registry_digest capstone/ai-gateway "$t")" = "$dg" ] && found=$t; done
[ -n "$found" ] && pass "the digest is the pipeline's build (tag $found)" || fail "the running digest was not pushed by the pipeline"
wait_until 60 deployment_available capstone capstone-ai-gateway 2 && pass "≥2 replicas ready" || fail "fewer than 2 ready replicas"
k -n capstone get pdb -o name 2>/dev/null | grep -q . && pass "PodDisruptionBudget present" || fail "no PodDisruptionBudget"
[ "$(gw_chat "$B" -H "$H")" = 401 ] && pass "no key → 401" || fail "requests without the API key are not rejected"
[ "$(gw_chat "$B" -H "$H" -H "Authorization: Bearer $KEY")" = 200 ] && pass "with the key through the edge → 200" || fail "authenticated chat through capstone.localhost fails"
check "helm test capstone" "helm test capstone -n capstone --logs" h test capstone -n capstone --timeout 2m

section "4. Observable"
# gw_chat falls back to /v1/chat, so the traffic also reaches a swapped-in Course 1 gateway (CAPSTONE.md).
for _ in $(seq 1 15); do gw_chat "$B" -H "$H" -H "Authorization: Bearer $KEY" >/dev/null; done
n=0; for _ in $(seq 1 12); do
  n=$(prom_query "sum(gateway_tokens_total{service_name=\"$SVC\"})" | jq -r '.[0].value[1] // 0'); awk -v n="$n" 'BEGIN{exit !(n>0)}' && break; sleep 10; done
awk -v n="$n" 'BEGIN{exit !(n>0)}' && pass "metrics: $n tokens counted for $SVC in Prometheus (gateway_tokens_total)" || fail "no metrics for $SVC" "otel.endpoint / otel.serviceName"
t=""; for _ in $(seq 1 12); do
  t=$(tempo_get "/api/search?q=%7Bresource.service.name%3D%22$SVC%22%7D&limit=1" | jq -r '.traces[0].traceID // empty'); [ -n "$t" ] && break; sleep 10; done
[ -n "$t" ] && pass "traces: e.g. $t in Tempo — open it in Grafana (localhost:3300)" || fail "no traces for $SVC in Tempo"
finish
