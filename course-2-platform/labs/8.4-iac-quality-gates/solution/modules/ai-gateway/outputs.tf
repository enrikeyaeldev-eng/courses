output "url" {
  description = "Where the gateway answers through the edge Gateway"
  value       = "http://${var.hostname}:8088"
}

output "release" {
  description = "Helm release name"
  value       = helm_release.gateway.name
}
