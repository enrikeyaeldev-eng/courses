# Lab 8.1 — the same objects you wrote as YAML in Module 3, now declared in Terraform.
#   terraform init      download the provider (once)
#   terraform plan      what WOULD change — read it before every apply
#   terraform apply     make it so
#   terraform state list / terraform show   what Terraform believes exists

resource "kubernetes_namespace_v1" "lab" {
  metadata {
    name = "lab-8-1"
  }
}

resource "kubernetes_config_map_v1" "gateway" {
  metadata {
    name      = "gateway-config"
    namespace = kubernetes_namespace_v1.lab.metadata[0].name # a reference = an implicit dependency
  }
  data = {
    Gateway__Provider     = "mock"
    Gateway__DefaultModel = "mock-small"
  }
}

# TODO 1: a kubernetes_deployment_v1 "gateway" in the namespace above:
#         var.replicas pods, labels { app = "ai-gateway" }, one container "gateway" with var.image,
#         port 8080 named "http", env_from the ConfigMap above, readiness probe GET /readyz on port "http".
#         Tip: run "terraform plan" after each block you add.

# TODO 2: a kubernetes_service_v1 "gateway" (port 80 → target port "http") selecting app = ai-gateway.
