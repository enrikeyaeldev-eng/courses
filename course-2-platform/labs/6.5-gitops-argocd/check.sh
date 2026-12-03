#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
k -n argocd get deploy argocd-server >/dev/null 2>&1 || bail "Argo CD is not installed" "course start 6.5"
app() { k -n argocd get application lab65 -o jsonpath="$1" 2>/dev/null; }

section "Application lab65"
[ -n "$(app '{.metadata.name}')" ] || bail "no Application lab65" "kubectl apply -f repository.yaml -f application.yaml"
[ "$(app '{.spec.syncPolicy.automated.selfHeal}')" = true ] && [ "$(app '{.spec.syncPolicy.automated.prune}')" = true ] \
  && pass "automated sync with prune and selfHeal" || fail "syncPolicy.automated needs prune: true and selfHeal: true" "TODO 1"
wait_until 180 sh -c "[ \"\$(kubectl --context $KCTX -n argocd get application lab65 -o jsonpath='{.status.sync.status}/{.status.health.status}')\" = Synced/Healthy ]" \
  && pass "Synced and Healthy" || fail "status: $(app '{.status.sync.status}/{.status.health.status}') — $(app '{.status.conditions[0].message}' | cut -c1-160)" "Is the namespace created (CreateNamespace=true)? Is the repository reachable?"
wait_until 60 sh -c "[ \"\$(curl -s -o /dev/null -w %{http_code} -H 'Host: lab65.localhost' http://127.0.0.1:8088/readyz)\" = 200 ]" \
  && pass "lab65.localhost answers" || fail "lab65.localhost does not answer"

section "Self-healing: someone 'fixes' production by hand"
k -n lab-6-5 scale deploy lab65-ai-gateway --replicas=0 >/dev/null 2>&1
info "scaled lab65-ai-gateway to 0 behind Argo CD's back…"
wait_until 120 sh -c "[ \"\$(kubectl --context $KCTX -n lab-6-5 get deploy lab65-ai-gateway -o jsonpath='{.spec.replicas}')\" = 2 ]" \
  && pass "Argo CD put it back to 2 replicas (desired state wins)" || fail "the manual change stuck" "selfHeal: true"
finish
