## Hint 1
`cp terraform.tfvars.example terraform.tfvars` and fill in `owner` and `admin_principal_arn` (`aws sts get-caller-identity --query Arn --output text`). Then `terraform plan -out=tfplan`, read it, and answer plan-notes.md *before* you apply.

## Hint 2
`terraform apply tfplan` takes about 15 minutes (EKS is slow to create). Then run the command from `terraform output kubeconfig_command` and `kubectl --context course-eks get nodes`. From here on, the meter is running: end every session with `course aws teardown`.
