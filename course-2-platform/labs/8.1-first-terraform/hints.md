## Hint 1
Terraform blocks mirror the YAML you know: `metadata {}`, then `spec {}`, then `template {}`, then `spec {}`, then `container {}`. Lists become repeated blocks (`port {}`, `env_from {}`). The provider docs show a full example: search for "kubernetes_deployment_v1" on registry.terraform.io.

## Hint 2
Reference, don't repeat: `namespace = kubernetes_namespace_v1.lab.metadata[0].name`. `metadata` is a list of one, hence the `[0]`. References also tell Terraform the order to create things.

## Hint 3
`output "service_dns" { value = "${kubernetes_service_v1.gateway.metadata[0].name}.${kubernetes_service_v1.gateway.metadata[0].namespace}.svc.cluster.local" }`. Then `terraform apply`, which also updates outputs, and `terraform output service_dns`.
