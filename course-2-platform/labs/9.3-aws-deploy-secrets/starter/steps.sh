#!/usr/bin/env bash
# Lab 9.3 — run from workspace/9.3:  bash steps.sh
set -euo pipefail
TF="${TF:-terraform}"
REGION=$($TF -chdir=../9.2 output -raw region)
REPO=$($TF -chdir=../9.2 output -raw ecr_repository_url)        # 123456789012.dkr.ecr.<region>.amazonaws.com/course/ai-gateway

# Step 1 — push the gateway image to ECR (tags are immutable there: pushing 1.0.0 twice fails — good)
# TODO: log Docker in to ECR (aws ecr get-login-password … | docker login --username AWS --password-stdin <registry host>)
# TODO: build "$COURSE_ROOT/gateway" for linux/amd64 (EKS nodes are x86), tag $REPO:1.0.0, push — skip if it already exists

# Step 2 — the infrastructure for the app: secret container + Kubernetes secret + Helm release
$TF init -input=false
$TF apply -input=false -auto-approve -var "region=$REGION" -var "image_repository=$REPO"

# Step 3 — put the API key VALUE into Secrets Manager (never into a .tf file or Git), then apply again
# TODO: aws secretsmanager put-secret-value --secret-id course/gateway-api-key --secret-string "$(openssl rand -hex 16)"
#       only if the secret has no value yet
$TF apply -input=false -auto-approve -var "region=$REGION" -var "image_repository=$REPO" -var "read_secret=true"
