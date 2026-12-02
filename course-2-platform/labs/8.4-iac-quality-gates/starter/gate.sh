#!/usr/bin/env bash
# TODO 3: the quality gate you would run in CI (and before every push). It must stop at the first failure.
#   1. formatting check        2. init (no backend) + validate     3. tflint
#   4. trivy config scan (HIGH,CRITICAL fail)                      5. terraform test
# Run it from the lab folder:  bash gate.sh      (TF=tofu bash gate.sh for OpenTofu)
set -euo pipefail
TF="${TF:-terraform}"
cd modules/ai-gateway
echo "TODO"; exit 1
