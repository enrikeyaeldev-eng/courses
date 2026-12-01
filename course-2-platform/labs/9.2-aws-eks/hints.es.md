## Pista 1
`cp terraform.tfvars.example terraform.tfvars` y completa `owner` y `admin_principal_arn` (`aws sts get-caller-identity --query Arn --output text`). Luego `terraform plan -out=tfplan`, léelo y responde plan-notes.md *antes* de aplicar.

## Pista 2
`terraform apply tfplan` tarda unos 15 minutos (EKS tarda en crearse). Luego ejecuta el comando de `terraform output kubeconfig_command` y `kubectl --context course-eks get nodes`. Desde aquí el taxímetro corre: termina cada sesión con `course aws teardown`.
