#!/usr/bin/env bash
set -euo pipefail
# helm rollback without a revision number = the previous revision; --wait until it is healthy again
helm --kube-context kind-course rollback lab103 -n lab-10-3 --wait --timeout 3m
