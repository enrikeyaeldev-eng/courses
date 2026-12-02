#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
NS=lab-10-4; H='Host: lab104.localhost'; B=http://127.0.0.1:8088

section "Service restored?"
wait_until 30 deployment_available $NS ai-gateway 2 && pass "2 gateway pods Ready" || fail "gateway pods not Ready" "kubectl -n $NS get pods; kubectl -n $NS describe pod -l app=ai-gateway"
r=$(k -n $NS get pods -l app=ai-gateway -o jsonpath='{range .items[*]}{.status.containerStatuses[0].restartCount}{" "}{end}')
max=0; for n in $r; do [ "$n" -gt "$max" ] && max=$n; done
[ "$max" = 0 ] && pass "no restarts on the current pods" || fail "current pods have restarted ($r) — something still kills them" "kubectl -n $NS describe pod … (Last State)"
[ "$(k -n $NS get endpointslices -l kubernetes.io/service-name=qdrant -o jsonpath='{.items[*].endpoints[*].addresses[0]}' | wc -w | tr -d ' ')" -ge 1 ] \
  && pass "the qdrant Service has endpoints" || fail "the qdrant Service has no endpoints"
c=$(http_code "$B/readyz" -H "$H"); [ "$c" = 200 ] && pass "lab104.localhost/readyz → 200" || fail "lab104.localhost/readyz → $c" "kubectl -n $NS describe httproute ai-gateway"
# Right after a rollout, a terminating old pod can stay in the edge's endpoint list for a few seconds and answer 502,
# so give a correct fix up to 30 s before failing (same lag as lab 5.1).
chat_ok() { [ "$(gw_chat "$B" -H "$H")" = 200 ]; }
wait_until 30 chat_ok && pass "chat works through the edge" || fail "chat through the edge fails" "If /readyz is 200, wait a minute and check again; otherwise kubectl -n $NS logs deploy/ai-gateway"
up=$(http_body "$B/v1/rag/documents" -X POST -H "$H" -H 'content-type: application/json' -d '{"documents":[{"id":"gameday","text":"The incident was resolved by fixing four configuration faults"}]}')
ans=$(http_body "$B/v1/rag/query" -X POST -H "$H" -H 'content-type: application/json' -d '{"query":"how was the incident resolved","top_k":1}')
[ "$(printf '%s' "$ans" | jq -r '.matches[0].id // ""' 2>/dev/null)" = gameday ] && pass "document search works (RAG round trip through Qdrant)" || fail "document search fails" "$(printf '%s' "$up" | cut -c1-120)"

section "Incident summary (incident.md)"
[ -f incident.md ] || bail "no incident.md"
grep -q 'TODO' incident.md && fail "incident.md still contains TODO" "Fill in every section"
for s in Summary Impact Timeline "Root causes" "Action items"; do grep -q "^## $s" incident.md || fail "missing section: $s"; done
rc=$(awk '/^## Root causes/{f=1;next} /^## /{f=0} f && /^[-*] /' incident.md | wc -l | tr -d ' ')
[ "$rc" -ge 4 ] && pass "$rc root causes listed (there were 4 independent faults)" || fail "only $rc root cause bullet(s); there were 4 independent faults" "Each fix you made is a root cause"
ai=$(awk '/^## Action items/{f=1;next} /^## /{f=0} f && /^[-*] /' incident.md | wc -l | tr -d ' ')
[ "$ai" -ge 2 ] && pass "$ai action items" || fail "fewer than 2 action items" "Prevent or detect earlier"
grep -Eiq '(someone|he|she|they) (forgot|failed to|messed|broke)|human error|careless' incident.md && fail "the summary blames a person" "Blameless: what did the system allow?" || pass "blameless wording"
grep -Eq '[0-9]{1,2}:[0-9]{2}' incident.md && pass "timeline has timestamps" || fail "timeline has no timestamps"
finish
