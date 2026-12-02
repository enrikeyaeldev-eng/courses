output "service_dns" {
  value = "${kubernetes_service_v1.gateway.metadata[0].name}.${kubernetes_service_v1.gateway.metadata[0].namespace}.svc.cluster.local"
}
