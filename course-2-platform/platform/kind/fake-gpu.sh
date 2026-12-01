#!/usr/bin/env bash
# Pretends the course node has accelerators, so you can practise GPU scheduling on a laptop.
#   on  → node advertises 1 × example.com/gpu, gets label + taint like a real GPU node pool
#   off → removes all three (run by the lab's cleanup; other labs need the node untainted)
# Real clusters do the same through a device plugin (e.g. NVIDIA's) or, newer, DRA drivers.
set -eu
. "$(cd "$(dirname "$0")/../.." && pwd)/bin/lib.sh"
NODE="${CLUSTER_NAME}-control-plane"
case "${1:-on}" in
  on)
    k get --raw "/api/v1/nodes/$NODE" >/dev/null
    k patch node "$NODE" --subresource=status --type=json \
      -p '[{"op":"add","path":"/status/capacity/example.com~1gpu","value":"1"}]' >/dev/null
    k label node "$NODE" course.platform/accelerator=fake-gpu --overwrite >/dev/null
    k taint node "$NODE" course.platform/accelerator=fake-gpu:NoSchedule --overwrite >/dev/null
    info "node $NODE now advertises 1 × example.com/gpu and is tainted course.platform/accelerator=fake-gpu:NoSchedule"
    info "until 'course reset 5.2' (or 'bash platform/kind/fake-gpu.sh off'), new pods without the toleration stay Pending" ;;
  off)
    k taint node "$NODE" course.platform/accelerator- >/dev/null 2>&1 || true
    k label node "$NODE" course.platform/accelerator- >/dev/null 2>&1 || true
    k patch node "$NODE" --subresource=status --type=json \
      -p '[{"op":"remove","path":"/status/capacity/example.com~1gpu"}]' >/dev/null 2>&1 || true
    info "fake GPU removed from $NODE" ;;
  *) echo "usage: fake-gpu.sh on|off"; exit 2 ;;
esac
