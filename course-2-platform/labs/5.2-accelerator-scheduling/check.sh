#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
NS=lab-5-2; NODE="${CLUSTER_NAME}-control-plane"
[ "$(k get node "$NODE" -o jsonpath='{.status.capacity.example\.com/gpu}')" = 1 ] \
  || bail "the node does not advertise example.com/gpu" "Run 'course start 5.2' again (it runs platform/kind/fake-gpu.sh on)."

section "The inference pod is scheduled and running"
wait_until 60 deployment_available $NS inference 1 && pass "inference is Running and Ready" || {
  reason=$(k -n $NS get events --field-selector reason=FailedScheduling -o jsonpath='{.items[-1:].message}' 2>/dev/null)
  fail "inference is not Ready" "Scheduler says: ${reason:-<no event; kubectl -n $NS describe pod -l app=inference>}"
}

section "The pod spec says what it needs"
json=$(k -n $NS get deploy inference -o json 2>/dev/null)
spec() { printf '%s' "$json" | jq -r "$1"; }
[ "$(spec '.spec.template.spec.containers[0].resources.limits["example.com/gpu"] // empty')" = 1 ] \
  && pass "limits: example.com/gpu: 1" || fail "the container does not claim example.com/gpu: 1" "TODO 3 — under resources.limits"
[ "$(spec '.spec.template.spec.nodeSelector["course.platform/accelerator"] // empty')" = fake-gpu ] \
  && pass "nodeSelector pins it to accelerator nodes" || fail "no nodeSelector course.platform/accelerator: fake-gpu" "TODO 1"
spec '.spec.template.spec.tolerations[]? | select(.key=="course.platform/accelerator" and .effect=="NoSchedule" and ((.operator=="Exists") or (.value=="fake-gpu"))) | .key' | grep -q . \
  && pass "toleration matches the node's taint" || fail "no toleration for course.platform/accelerator=fake-gpu:NoSchedule" "TODO 2"

section "The accelerator is really consumed"
# A second pod asking for one more GPU must be refused for lack of GPUs (not for the taint or selector).
k -n $NS delete pod gpu-probe --ignore-not-found --wait=true >/dev/null 2>&1
k -n $NS run gpu-probe --image=localhost:5001/ai-gateway:1.0.0 --restart=Never \
  --overrides='{"spec":{"tolerations":[{"key":"course.platform/accelerator","operator":"Exists","effect":"NoSchedule"}],"containers":[{"name":"gpu-probe","image":"localhost:5001/ai-gateway:1.0.0","resources":{"limits":{"example.com/gpu":"1"}}}]}}' >/dev/null 2>&1
msg=""
for _ in $(seq 20); do
  msg=$(k -n $NS get pod gpu-probe -o jsonpath='{.status.conditions[?(@.type=="PodScheduled")].message}' 2>/dev/null)
  [ -n "$msg" ] && break; sleep 1
done
k -n $NS delete pod gpu-probe --ignore-not-found --wait=false >/dev/null 2>&1
if printf '%s' "$msg" | grep -q 'Insufficient example.com/gpu'; then pass "a second GPU pod is Pending: Insufficient example.com/gpu"
else fail "a second GPU pod was not blocked by the GPU count (${msg:-it was scheduled})" "Your pod must hold the only GPU — TODO 3."; fi
finish
