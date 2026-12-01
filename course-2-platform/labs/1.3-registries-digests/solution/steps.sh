#!/usr/bin/env bash
# Lab 1.3 — solution
set -euo pipefail
cd "$(dirname "$0")"
GATEWAY_DIR="../../gateway"
R=localhost:5001/ai-gateway

docker build -q --build-arg APP_VERSION=1.3.0 -t $R:1.3.0 -t $R:1.3 "$GATEWAY_DIR"
docker push -q $R:1.3.0
docker push -q $R:1.3
# RepoDigests looks like localhost:5001/ai-gateway@sha256:abc... — keep the part after '@'
docker inspect --format '{{index .RepoDigests 0}}' $R:1.3.0 | cut -d@ -f2 > digest.txt

docker build -q --build-arg APP_VERSION=1.3.1 -t $R:1.3.1 -t $R:1.3 "$GATEWAY_DIR"
docker push -q $R:1.3.1
docker push -q $R:1.3
