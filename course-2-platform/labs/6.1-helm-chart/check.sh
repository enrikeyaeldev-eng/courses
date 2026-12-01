#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need helm jq kubectl
C=./ai-gateway
[ -f "$C/Chart.yaml" ] || bail "no chart at workspace/6.1/ai-gateway" "Run 'course start 6.1' and work inside workspace/6.1/."

# render [helm --set args] — renders the chart and prints a JSON array of objects (empty on error)
render() { helm template t "$C" "$@" 2>/dev/null | kubectl create --dry-run=client -o json -f - 2>/dev/null | jq -s '[.[] | if .kind=="List" then .items[] else . end]' 2>/dev/null; }
q() { printf '%s' "$1" | jq -r "$2" 2>/dev/null; }
dep() { q "$1" "[.[]|select(.kind==\"Deployment\")][0]$2"; }

section "Static checks (no cluster needed)"
check "helm lint --strict passes" "Run: helm lint --strict $C" helm lint --strict "$C"

d=$(render)
[ -n "$d" ] && [ "$d" != "[]" ] && pass "default values render valid Kubernetes objects" || bail "the chart does not render with default values" "Run: helm template t $C"

[ "$(dep "$d" '.spec.template.spec.containers[0].image')" = "localhost:5001/ai-gateway:1.0.0" ] \
  && pass "default image is repository:appVersion" \
  || fail "default image should be localhost:5001/ai-gateway:1.0.0 (tag defaults to appVersion)" "TODO 2 — default .Chart.AppVersion .Values.image.tag"

v=$(render --set replicaCount=3 --set image.tag=9.9.9)
[ "$(dep "$v" '.spec.replicas')" = 3 ] && pass "replicaCount is configurable" || fail "--set replicaCount=3 did not change replicas" "TODO 1"
[ "$(dep "$v" '.spec.template.spec.containers[0].image')" = "localhost:5001/ai-gateway:9.9.9" ] \
  && pass "image.tag is configurable" || fail "--set image.tag=9.9.9 did not change the image" "TODO 2"

dg="sha256:$(printf '%064d' 0)"
v=$(render --set image.digest=$dg)
[ "$(dep "$v" '.spec.template.spec.containers[0].image')" = "localhost:5001/ai-gateway@$dg" ] \
  && pass "image.digest wins over the tag (repo@sha256:…)" || fail "--set image.digest=… should render repository@digest" "TODO 2 — use 'if .Values.image.digest'"

v=$(render --set autoscaling.enabled=true)
[ "$(dep "$v" '.spec.replicas // "absent"')" = absent ] \
  && pass "replicas is omitted when autoscaling is on" || fail "replicas is still set with autoscaling.enabled=true" "TODO 1 — wrap it in 'if not .Values.autoscaling.enabled'"

[ "$(dep "$d" '.spec.template.spec.containers[0] | [.startupProbe.httpGet.path, .readinessProbe.httpGet.path, .livenessProbe.httpGet.path] | join(",")')" = "/healthz,/readyz,/healthz" ] \
  && pass "startup, readiness and liveness probes come from values" \
  || fail "probes missing or wrong (startup /healthz, readiness /readyz, liveness /healthz)" "TODO 3"
v=$(render --set probes.liveness.enabled=false --set probes.readiness.path=/health/ready)
[ "$(dep "$v" '.spec.template.spec.containers[0] | (.livenessProbe==null) and (.readinessProbe.httpGet.path=="/health/ready")')" = true ] \
  && pass "probes can be switched off and re-pathed (needed for the Course 1 gateway)" || fail "probes ignore probes.*.enabled or probes.*.path" "TODO 3"

[ "$(q "$d" '[.[]|select(.kind=="HTTPRoute")]|length')" = 0 ] \
  && pass "no HTTPRoute by default" || fail "an HTTPRoute renders although route.enabled is false" "TODO 4 — wrap it in 'if .Values.route.enabled'"
v=$(render --set route.enabled=true --set route.hostname=x.localhost --set route.timeout=77s)
svc=$(q "$v" '[.[]|select(.kind=="Service")][0].metadata.name')
r=$(q "$v" '[.[]|select(.kind=="HTTPRoute")][0] // {} | [.spec.hostnames[0], .spec.rules[0].timeouts.request, .spec.parentRefs[0].name, .spec.parentRefs[0].namespace, .spec.rules[0].backendRefs[0].name, (.spec.rules[0].backendRefs[0].port|tostring)] | join(" ")')
[ "$r" = "x.localhost 77s edge gateway-system $svc 80" ] \
  && pass "HTTPRoute: hostname, timeout, parent Gateway and backend come from values" \
  || fail "the HTTPRoute is missing or not wired to values (got: ${r:-nothing})" "TODO 4"
if helm template t "$C" --set route.enabled=true >/dev/null 2>&1; then
  fail "route.enabled=true without a hostname should fail to render" "TODO 4 — the 'fail' function"
else pass "a route without a hostname fails with a message"; fi

section "Installed release"
need_cluster
info "install/upgrade: helm upgrade --install lab61 ./ai-gateway -n lab-6-1 --set route.enabled=true --set route.hostname=lab61.localhost --wait"
st=$(h status lab61 -n lab-6-1 -o json 2>/dev/null | jq -r '.info.status // empty')
[ "$st" = deployed ] && pass "release lab61 is deployed" || bail "release lab61 not found or not deployed (${st:-missing})" "Install it with the command above."
wait_until 90 sh -c "[ \"\$(curl -s -o /dev/null -w %{http_code} -H 'Host: lab61.localhost' http://127.0.0.1:8088/readyz)\" = 200 ]" \
  && pass "http://lab61.localhost:8088 reaches the gateway" || fail "lab61.localhost does not answer through the edge" "kubectl -n lab-6-1 get httproute,svc,pods"
[ "$(gw_chat http://127.0.0.1:8088 -H 'Host: lab61.localhost')" = 200 ] && pass "chat works through the route" || fail "chat through the route failed"
check "helm test lab61 passes" "helm test lab61 -n lab-6-1 --logs" h test lab61 -n lab-6-1 --timeout 2m
finish
