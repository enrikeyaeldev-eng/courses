#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
NS=lab-3-2
for svc in chat rag edge; do
  section "$svc"
  want=$(k -n $NS get deploy $svc -o jsonpath='{.spec.replicas}' 2>/dev/null)
  if wait_until 30 deployment_available $NS $svc "${want:-1}"; then pass "deployment $svc: ${want} ready"; else
    reason=$(k -n $NS get pods -l app=$svc -o jsonpath='{range .items[*]}{.status.containerStatuses[0].state.waiting.reason}{" "}{end}' 2>/dev/null)
    fail "deployment $svc is not ready ${reason:+(pods: $reason)}" "kubectl -n $NS describe pod -l app=$svc   /   kubectl -n $NS logs -l app=$svc --previous"
  fi
  eps=$(k -n $NS get endpointslices -l kubernetes.io/service-name=$svc -o jsonpath='{range .items[*].endpoints[*]}{.addresses[0]}{"\n"}{end}' 2>/dev/null | grep -c .)
  if [ "$eps" -ge 1 ]; then pass "service $svc has $eps endpoint(s)"; else fail "service $svc has no endpoints" "Compare 'kubectl -n $NS get svc $svc -o yaml' selector with 'get pods --show-labels'"; continue; fi
  port_forward $NS "svc/$svc" 80
  c=$(gw_chat "http://127.0.0.1:$PF_PORT")
  [ "$c" = 200 ] && pass "service $svc answers chat requests" || fail "service $svc chat returned $c"
  stop_port_forward
done
section "Diagnosis"
if [ -f diagnosis.md ] && ! grep -q '<[A-Z]' diagnosis.md; then pass "diagnosis.md filled in"; else fail "diagnosis.md still has placeholders" "Writing the command that revealed each cause is the part you will reuse at work."; fi
finish
