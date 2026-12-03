#!/usr/bin/env bash
# Helpers for the optional, PAID AWS module (M9).
#   course aws cost        what is running right now and roughly what it costs per hour
#   course aws teardown    terraform destroy + leftovers check (run this at the end of EVERY session)
#   course aws leftovers   find anything tagged course=platform-eng (and common orphans); exit 1 if found
set -u
. "$(cd "$(dirname "$0")/../.." && pwd)/bin/lib.sh"
TFDIR="${COURSE_AWS_TFDIR:-$COURSE_ROOT/workspace/9.2}"
[ -d "$TFDIR" ] || TFDIR="$COURSE_ROOT/platform/aws/terraform"
REGION="${AWS_REGION:-${AWS_DEFAULT_REGION:-$($TF -chdir="$TFDIR" output -raw region 2>/dev/null || echo us-east-2)}}"
TAG_KEY=course; TAG_VAL=platform-eng

need aws jq
aws sts get-caller-identity >/dev/null 2>&1 || bail "AWS CLI is not logged in" "aws configure sso   (or aws configure) — see lab 9.1"
A() { aws --region "$REGION" --output json "$@"; }

cost() {
  section "Running in $REGION (account $(aws sts get-caller-identity --query Account --output text))"
  local eks nodes ips lbs nat total
  eks=$(A eks list-clusters | jq '.clusters|length')
  nodes=$(A ec2 describe-instances --filters "Name=instance-state-name,Values=running" "Name=tag:$TAG_KEY,Values=$TAG_VAL" | jq '[.Reservations[].Instances[]]|length')
  # node group instances are tagged through the launch template only on newer setups; count EKS-owned too
  [ "$nodes" = 0 ] && nodes=$(A ec2 describe-instances --filters "Name=instance-state-name,Values=running" "Name=tag-key,Values=eks:cluster-name" | jq '[.Reservations[].Instances[]]|length')
  ips=$(A ec2 describe-network-interfaces --filters "Name=vpc-id,Values=$(A ec2 describe-vpcs --filters "Name=tag:$TAG_KEY,Values=$TAG_VAL" | jq -r '[.Vpcs[].VpcId]|join(",")')" 2>/dev/null | jq '[.NetworkInterfaces[]|select(.Association.PublicIp)]|length' 2>/dev/null || echo 0)
  lbs=$(A elbv2 describe-load-balancers | jq '.LoadBalancers|length')
  nat=$(A ec2 describe-nat-gateways --filter "Name=state,Values=available" | jq '.NatGateways|length')
  printf '  EKS clusters      %s × US$0.10/h\n' "$eks"
  printf '  EC2 nodes         %s × ~US$0.021/h (t3.small, on-demand, Ohio)\n' "$nodes"
  printf '  public IPv4       %s × US$0.005/h\n' "${ips:-0}"
  printf '  load balancers    %s × ~US$0.0225/h + usage\n' "$lbs"
  printf '  NAT gateways      %s × US$0.045/h + US$0.045/GB\n' "$nat"
  total=$(awk -v e="$eks" -v n="$nodes" -v i="${ips:-0}" -v l="$lbs" -v g="$nat" 'BEGIN{printf "%.2f", e*0.10+n*0.0208+i*0.005+l*0.0225+g*0.045}')
  printf '\n  ≈ US$%s per hour  ≈ US$%s per day if you forget it\n' "$total" "$(awk -v t="$total" 'BEGIN{printf "%.2f", t*24}')"
  echo "  (list prices, Dec 2026; check the AWS Billing console for the truth)"
}

leftovers() {
  section "Looking for leftovers in $REGION"
  local n=0 arns
  arns=$(A resourcegroupstaggingapi get-resources --tag-filters "Key=$TAG_KEY,Values=$TAG_VAL" | jq -r '.ResourceTagMappingList[].ResourceARN')
  if [ -n "$arns" ]; then
    n=$((n + $(printf '%s\n' "$arns" | wc -l)))
    printf '%s\n' "$arns" | while read -r a; do fail "still exists (tagged): $a"; done
  fi
  # Things that are often created by Kubernetes/AWS on your behalf and never tagged by Terraform:
  local c
  c=$(A elbv2 describe-load-balancers | jq -r '.LoadBalancers[] | select(.LoadBalancerName|test("^k8s-|^a[0-9a-f]{20,}")) | .LoadBalancerArn')
  [ -n "$c" ] && { n=$((n+1)); fail "load balancer(s) created by a Kubernetes Service: $c" "Delete LoadBalancer Services BEFORE destroying the cluster"; }
  c=$(A ec2 describe-volumes --filters "Name=status,Values=available" "Name=tag-key,Values=kubernetes.io/created-for/pvc/name" | jq -r '.Volumes[].VolumeId')
  [ -n "$c" ] && { n=$((n+1)); fail "orphaned EBS volumes from PVCs: $c" "aws ec2 delete-volume --volume-id …"; }
  c=$(A ec2 describe-addresses | jq -r '.Addresses[] | select(.AssociationId==null) | .AllocationId')
  [ -n "$c" ] && { n=$((n+1)); fail "unattached Elastic IPs (billed hourly): $c" "aws ec2 release-address --allocation-id …"; }
  c=$(A ec2 describe-nat-gateways --filter "Name=state,Values=available" | jq -r '.NatGateways[].NatGatewayId')
  [ -n "$c" ] && { n=$((n+1)); fail "NAT gateways running: $c"; }
  c=$(A logs describe-log-groups --log-group-name-prefix /aws/eks/ | jq -r '.logGroups[].logGroupName')
  [ -n "$c" ] && { n=$((n+1)); fail "EKS log groups (storage is billed): $c" "aws logs delete-log-group --log-group-name …"; }
  c=$(A ecr describe-repositories | jq -r '.repositories[] | select(.repositoryName|startswith("course/")) | .repositoryName')
  [ -n "$c" ] && { n=$((n+1)); fail "ECR repositories: $c"; }
  [ "$n" = 0 ] && pass "nothing left in $REGION — your bill stops here"
  finish
}

teardown() {
  section "Teardown"
  if command -v kubectl >/dev/null && kubectl config get-contexts course-eks >/dev/null 2>&1; then
    info "deleting LoadBalancer Services and PVCs first (they create AWS resources Terraform does not know about)…"
    kubectl --context course-eks get svc -A -o json 2>/dev/null | jq -r '.items[]|select(.spec.type=="LoadBalancer")|"\(.metadata.namespace) \(.metadata.name)"' \
      | while read -r ns n; do kubectl --context course-eks -n "$ns" delete svc "$n" --wait=true; done
    kubectl --context course-eks delete pvc -A --all --wait=true >/dev/null 2>&1 || true
  fi
  if [ -d "$COURSE_ROOT/workspace/9.3/.terraform" ]; then
    info "terraform destroy in workspace/9.3 (app, secret) …"
    (cd "$COURSE_ROOT/workspace/9.3" && $TF destroy -input=false -auto-approve \
      -var "region=$REGION" -var "image_repository=$($TF -chdir="$TFDIR" output -raw ecr_repository_url 2>/dev/null || echo none)") \
      || fail "destroy in workspace/9.3 failed" "Fix and re-run 'course aws teardown'"
  fi
  info "terraform destroy in $TFDIR …"
  $TF -chdir="$TFDIR" destroy -input=false -auto-approve || fail "terraform destroy failed" "Read the error, fix, run 'course aws teardown' again"
  kubectl config delete-context course-eks >/dev/null 2>&1 || true
  leftovers
}

case "${1:-}" in
  cost) cost ;;
  leftovers) leftovers ;;
  teardown) teardown ;;
  *) echo "usage: course aws cost|teardown|leftovers"; exit 2 ;;
esac
