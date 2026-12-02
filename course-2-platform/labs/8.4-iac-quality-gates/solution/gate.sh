#!/usr/bin/env bash
set -euo pipefail
TF="${TF:-terraform}"
cd modules/ai-gateway
echo "== fmt";      $TF fmt -check -recursive
echo "== validate"; $TF init -backend=false -input=false >/dev/null && $TF validate
echo "== tflint";   tflint --init >/dev/null && tflint
echo "== trivy";    docker run --rm ${COURSE_DOCKER_EXTRA:-} -v "$PWD:/src:ro" aquasec/trivy:0.76.2 config --quiet --exit-code 1 --severity HIGH,CRITICAL /src
echo "== test";     $TF test
echo "gate passed"
