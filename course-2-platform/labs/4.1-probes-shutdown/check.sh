#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
NS=lab-4-1
spec=$(k -n $NS get deploy ai-gateway -o json 2>/dev/null) || bail "deployment ai-gateway not found" "kubectl apply -f workspace/4.1/deployment.yaml"
c='.spec.template.spec.containers[0]'
section "Probe configuration"
sp=$(jq -r "$c.startupProbe.httpGet.path // \"\"" <<<"$spec")
budget=$(jq -r "($c.startupProbe.periodSeconds // 10) * ($c.startupProbe.failureThreshold // 3)" <<<"$spec")
if [ -n "$sp" ] && [ "$budget" -ge 40 ]; then pass "startupProbe on $sp allows ${budget}s to start"; else fail "no startupProbe, or it allows only ${budget}s" "periodSeconds × failureThreshold must comfortably exceed the 25 s model load"; fi
rp=$(jq -r "$c.readinessProbe.httpGet.path // \"\"" <<<"$spec")
case "$rp" in /readyz|/health/ready) pass "readinessProbe on $rp" ;; "") fail "no readinessProbe" "TODO 3" ;; *) fail "readinessProbe checks $rp" "Readiness should check dependencies: /readyz" ;; esac
lp=$(jq -r "$c.livenessProbe.httpGet.path // \"\"" <<<"$spec")
case "$lp" in /healthz|/health/live) pass "livenessProbe on $lp (no dependency checks — a DB outage must not restart pods)" ;; /readyz|/health/ready) fail "livenessProbe uses $lp" "If Qdrant goes down, every pod would be killed and restarted. Liveness = /healthz." ;; *) fail "livenessProbe missing or wrong ($lp)" ;; esac
section "Graceful shutdown"
grace=$(jq -r '.spec.template.spec.terminationGracePeriodSeconds // 30' <<<"$spec")
drain=$(jq -r "[$c.env[]? | select(.name==\"Gateway__ShutdownTimeoutSeconds\") | .value][0] // \"30\"" <<<"$spec")
pre=$(jq -r "$c.lifecycle.preStop.sleep.seconds // 0" <<<"$spec")
[ "$pre" -ge 3 ] && pass "preStop sleep ${pre}s" || fail "no preStop sleep" "lifecycle: { preStop: { sleep: { seconds: 5 } } } — the chiseled image has no 'sleep' binary, so use the built-in sleep action"
if [ "$grace" -gt $((drain + pre)) ]; then pass "grace period ${grace}s > drain ${drain}s + preStop ${pre}s"; else fail "grace period ${grace}s is not longer than drain ${drain}s + preStop ${pre}s" "Kubernetes SIGKILLs the pod when the grace period ends — in-flight AI requests would be cut."; fi
section "Behaviour"
if wait_until 120 deployment_available $NS ai-gateway 2; then pass "2 pods ready"; else fail "pods not ready after 120 s" "kubectl -n $NS get pods -w ; kubectl -n $NS describe pod ..."; fi
# only pods of the current ReplicaSet that are not being deleted
hash=$(k -n $NS get rs -l app.kubernetes.io/name=ai-gateway -o json | jq -r '[.items[] | select(.status.replicas > 0)] | sort_by(.metadata.annotations["deployment.kubernetes.io/revision"] | tonumber) | last | .metadata.labels["pod-template-hash"]')
restarts=$(k -n $NS get pods -l "app.kubernetes.io/name=ai-gateway,pod-template-hash=$hash" -o json | jq '[.items[] | select(.metadata.deletionTimestamp == null) | .status.containerStatuses[0].restartCount] | max // 0')
[ "${restarts:-0}" -eq 0 ] && pass "no restarts (the liveness probe did not kill a slow start)" || fail "pods restarted ${restarts} time(s)" "After fixing, run: kubectl -n $NS rollout restart deploy/ai-gateway and check again."
finish
