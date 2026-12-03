#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need aws jq kubectl "$TF"
section "Plan reading"
grep -q TODO plan-notes.md && fail "plan-notes.md still has TODOs" "Answer from 'terraform plan' before you apply" || pass "plan-notes.md answered"
section "What exists in AWS"
name=$($TF output -raw cluster_name 2>/dev/null); region=$($TF output -raw region 2>/dev/null)
[ -n "$name" ] || bail "no Terraform outputs — not applied yet" "terraform apply (≈ 15 min)"
st=$(aws eks describe-cluster --region "$region" --name "$name" --query cluster.status --output text 2>/dev/null)
[ "$st" = ACTIVE ] && pass "EKS cluster $name is ACTIVE" || fail "EKS cluster status: ${st:-missing}"
am=$(aws eks describe-cluster --region "$region" --name "$name" --query cluster.accessConfig.authenticationMode --output text 2>/dev/null)
[ "$am" = API ] && pass "authentication via access entries (API)" || fail "authentication mode is $am"
kubectl --context course-eks get nodes >/dev/null 2>&1 || bail "kubectl context course-eks does not work" "$($TF output -raw kubeconfig_command)"
n=$(kubectl --context course-eks get nodes --no-headers 2>/dev/null | grep -c ' Ready')
[ "$n" -ge 1 ] && pass "$n node(s) Ready" || fail "no Ready nodes"
repo=$(aws ecr describe-repositories --region "$region" --repository-names course/ai-gateway --output json 2>/dev/null)
[ "$(printf '%s' "$repo" | jq -r '.repositories[0].imageScanningConfiguration.scanOnPush')" = true ] && pass "ECR repo scans on push" || fail "ECR repo missing or not scanning on push"
[ "$(printf '%s' "$repo" | jq -r '.repositories[0].imageTagMutability')" = IMMUTABLE ] && pass "ECR tags are immutable" || fail "ECR tags are mutable"
tags=$(aws eks describe-cluster --region "$region" --name "$name" --query cluster.tags --output json)
[ "$(printf '%s' "$tags" | jq -r .course)" = platform-eng ] && pass "resources carry the course tag (leftovers can find them)" || fail "cluster is missing the course=platform-eng tag"
info "Running cost right now:"; bash "$COURSE_ROOT/platform/aws/aws.sh" cost 2>/dev/null | tail -3
finish
