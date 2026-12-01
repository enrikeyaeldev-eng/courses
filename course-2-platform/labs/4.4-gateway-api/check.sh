#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
section "Gateway (platform)"
gw=$(k -n gateway-system get gateway edge -o json 2>/dev/null) || bail "Gateway gateway-system/edge not found" "kubectl apply -f workspace/4.4/edge-gateway.yaml"
[ "$(jq -r '.spec.gatewayClassName' <<<"$gw")" = traefik ] && pass "gatewayClassName traefik" || fail "gatewayClassName is $(jq -r '.spec.gatewayClassName' <<<"$gw")" "kubectl get gatewayclass"
[ "$(jq -r '.spec.listeners[0].allowedRoutes.namespaces.from // "Same"' <<<"$gw")" = All ] && pass "accepts routes from all namespaces" || fail "listener only accepts routes from its own namespace" "allowedRoutes: { namespaces: { from: All } }"
if wait_until 30 sh -c "kubectl --context $KCTX -n gateway-system get gateway edge -o jsonpath='{.status.conditions[?(@.type==\"Programmed\")].status}' | grep -q True"; then pass "Gateway is Programmed"; else fail "Gateway not Programmed" "kubectl -n gateway-system describe gateway edge — is the listener port 8000?"; fi
section "HTTPRoute (application)"
rt=$(k -n lab-4-4 get httproute ai-gateway -o json 2>/dev/null) || bail "HTTPRoute lab-4-4/ai-gateway not found" "kubectl apply -f workspace/4.4/httproute.yaml"
jq -e '.spec.hostnames[]? | select(.=="lab44.localhost")' >/dev/null <<<"$rt" && pass "hostname lab44.localhost" || fail "hostname lab44.localhost missing"
if wait_until 30 sh -c "kubectl --context $KCTX -n lab-4-4 get httproute ai-gateway -o jsonpath='{.status.parents[0].conditions[?(@.type==\"Accepted\")].status}' | grep -q True"; then pass "route Accepted by the Gateway"; else fail "route not Accepted" "kubectl -n lab-4-4 describe httproute ai-gateway (Status → Parents → Conditions)"; fi
section "Traffic through localhost:8088"
H="Host: lab44.localhost"
if wait_until 30 sh -c "[ \"\$(curl -s -o /dev/null -w %{http_code} -H '$H' http://127.0.0.1:8088/healthz)\" = 200 ]"; then pass "http://lab44.localhost:8088/healthz → 200"; else fail "http://lab44.localhost:8088/healthz → $(http_code http://127.0.0.1:8088/healthz -H "$H")" "404 = no matching route; 500/503 = route matched but backend wrong (Service name/port)"; fi
c=$(gw_chat http://127.0.0.1:8088 -H "$H")
[ "$c" = 200 ] && pass "chat works through the Gateway" || fail "chat through the Gateway returned $c"
finish
