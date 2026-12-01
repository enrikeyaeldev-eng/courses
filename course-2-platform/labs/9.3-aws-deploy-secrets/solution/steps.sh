#!/usr/bin/env bash
# Lab 9.3 — run from workspace/9.3:  bash steps.sh
set -euo pipefail
TF="${TF:-terraform}"
REGION=$($TF -chdir=../9.2 output -raw region)
REPO=$($TF -chdir=../9.2 output -raw ecr_repository_url)        # 123456789012.dkr.ecr.<region>.amazonaws.com/course/ai-gateway

# Step 1 — push the gateway image to ECR (tags are immutable there: pushing 1.0.0 twice fails — good)
aws ecr get-login-password --region "$REGION" | docker login --username AWS --password-stdin "${REPO%%/*}"
if ! aws ecr describe-images --region "$REGION" --repository-name course/ai-gateway --image-ids imageTag=1.0.0 >/dev/null 2>&1; then
  docker build --platform linux/amd64 --build-arg APP_VERSION=1.0.0 -t "$REPO:1.0.0" "$COURSE_ROOT/gateway"
  docker push "$REPO:1.0.0"
fi

# Step 2 — the infrastructure for the app: secret container + Kubernetes secret + Helm release
$TF init -input=false
$TF apply -input=false -auto-approve -var "region=$REGION" -var "image_repository=$REPO"

# Step 3 — put the API key VALUE into Secrets Manager (never into a .tf file or Git), then apply again
aws secretsmanager get-secret-value --region "$REGION" --secret-id course/gateway-api-key >/dev/null 2>&1 \
  || aws secretsmanager put-secret-value --region "$REGION" --secret-id course/gateway-api-key --secret-string "$(openssl rand -hex 16)" >/dev/null
$TF apply -input=false -auto-approve -var "region=$REGION" -var "image_repository=$REPO" -var "read_secret=true"
