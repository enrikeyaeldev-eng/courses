## Pista 1
Los bloques de Terraform reflejan el YAML que ya conoces: `metadata {}`, luego `spec {}`, luego `template {}`, luego `spec {}`, luego `container {}`. Las listas se vuelven bloques repetidos (`port {}`, `env_from {}`). La documentación del provider trae un ejemplo completo: busca "kubernetes_deployment_v1" en registry.terraform.io.

## Pista 2
Referencia, no repitas: `namespace = kubernetes_namespace_v1.lab.metadata[0].name`. `metadata` es una lista de un elemento, por eso el `[0]`. Las referencias también le dicen a Terraform en qué orden crear las cosas.

## Pista 3
`output "service_dns" { value = "${kubernetes_service_v1.gateway.metadata[0].name}.${kubernetes_service_v1.gateway.metadata[0].namespace}.svc.cluster.local" }`. Luego `terraform apply`, que también actualiza los outputs, y `terraform output service_dns`.
