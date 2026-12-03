#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need aws jq kubectl helm
KC="kubectl --context course-eks"
$KC get nodes >/dev/null 2>&1 || bail "EKS cluster not reachable (context course-eks)" "lab 9.2"
REGION=$($TF -chdir=../9.2 output -raw region 2>/dev/null || echo us-east-2)
section "Image from ECR"
img=$($KC -n gateway get deploy -l app.kubernetes.io/instance=gateway -o jsonpath='{.items[0].spec.template.spec.containers[0].image}' 2>/dev/null)
case "$img" in *.dkr.ecr.*.amazonaws.com/course/ai-gateway:1.0.0) pass "runs $img";; *) fail "image is '${img:-none}'" "steps.sh step 1 + image_repository";; esac
wait_until 180 sh -c "[ \"\$($KC -n gateway get deploy -l app.kubernetes.io/instance=gateway -o jsonpath='{.items[0].status.readyReplicas}')\" -ge 1 ]" \
  && pass "pods are Ready (pulled from ECR with the node role's pull-only policy)" || fail "pods not Ready" "$KC -n gateway describe pods"
section "Secret from Secrets Manager"
key=$(aws secretsmanager get-secret-value --region "$REGION" --secret-id course/gateway-api-key --query SecretString --output text 2>/dev/null)
[ -n "$key" ] && pass "Secrets Manager holds course/gateway-api-key" || fail "no value in course/gateway-api-key" "steps.sh step 3"
grep -q 'api-key' main.tf && ! grep -Eq '"[0-9a-f]{32}"' main.tf && pass "no secret value in the code" || fail "main.tf looks like it contains a secret value"
$KC -n gateway get secret gateway-api-key >/dev/null 2>&1 && pass "Kubernetes Secret gateway-api-key exists" || fail "Kubernetes Secret missing" "TODO 2"
svc=$($KC -n gateway get svc -l app.kubernetes.io/instance=gateway -o jsonpath='{.items[0].metadata.name}')
PF_PORT=$(free_port); $KC -n gateway port-forward "svc/$svc" "$PF_PORT:80" >/dev/null 2>&1 & PF_PID=$!
wait_until 20 curl -s -o /dev/null "http://127.0.0.1:$PF_PORT/healthz"
[ "$(gw_chat "http://127.0.0.1:$PF_PORT")" = 401 ] && pass "chat without the key → 401" || fail "chat without the key was not rejected" "TODO 3 — gateway.apiKeySecret.name"
[ "$(gw_chat "http://127.0.0.1:$PF_PORT" -H "Authorization: Bearer $key")" = 200 ] && pass "chat with the key → 200" || fail "chat with the key failed"
info "This is billing by the hour. When you are done today: course aws teardown"
finish
