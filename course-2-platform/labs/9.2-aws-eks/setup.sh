. "$COURSE_ROOT/bin/lib.sh"; need aws "$TF" kubectl
aws sts get-caller-identity >/dev/null 2>&1 || bail "AWS CLI not logged in" "aws configure sso"
[ -f "$WS/eks.tf" ] || cp "$COURSE_ROOT"/platform/aws/terraform/*.tf "$COURSE_ROOT"/platform/aws/terraform/terraform.tfvars.example "$WS/"
aws budgets describe-budget --account-id "$(aws sts get-caller-identity --query Account --output text)" --budget-name course-budget >/dev/null 2>&1 \
  || bail "no budget alarm yet" "Do lab 9.1 first — no paid resources without a budget alarm."
echo "COST: ≈ US\$0.30–0.35 per hour from 'terraform apply' until 'course aws teardown'."
