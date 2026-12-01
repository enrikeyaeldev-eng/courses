#!/usr/bin/env bash
# Lab 1.3 — write the commands you ran here, so you (and the checker) can replay them.
# The registry runs at localhost:5001 (start it with: course cluster registry).
set -euo pipefail
cd "$(dirname "$0")"
GATEWAY_DIR="../../gateway"

# TODO 1: build the gateway image with --build-arg APP_VERSION=1.3.0 and tag it
#         localhost:5001/ai-gateway:1.3.0  AND  localhost:5001/ai-gateway:1.3
# TODO 2: push both tags
# TODO 3: save the image digest (sha256:...) of 1.3.0 into digest.txt
#         hint: docker inspect --format '{{index .RepoDigests 0}}' localhost:5001/ai-gateway:1.3.0
# TODO 4: build again with APP_VERSION=1.3.1, tag it :1.3.1 and :1.3 (the "1.3" tag moves!), push both
