resource "kubernetes_namespace_v1" "lab" {
  metadata {
    name = "lab-8-1"
  }
}

resource "kubernetes_config_map_v1" "gateway" {
  metadata {
    name      = "gateway-config"
    namespace = kubernetes_namespace_v1.lab.metadata[0].name
  }
  data = {
    Gateway__Provider     = "mock"
    Gateway__DefaultModel = "mock-small"
  }
}

resource "kubernetes_deployment_v1" "gateway" {
  metadata {
    name      = "ai-gateway"
    namespace = kubernetes_namespace_v1.lab.metadata[0].name
    labels    = { app = "ai-gateway" }
  }
  spec {
    replicas = var.replicas
    selector {
      match_labels = { app = "ai-gateway" }
    }
    template {
      metadata {
        labels = { app = "ai-gateway" }
      }
      spec {
        container {
          name  = "gateway"
          image = var.image
          port {
            name           = "http"
            container_port = 8080
          }
          env_from {
            config_map_ref {
              name = kubernetes_config_map_v1.gateway.metadata[0].name
            }
          }
          readiness_probe {
            http_get {
              path = "/readyz"
              port = "http"
            }
          }
        }
      }
    }
  }
}

resource "kubernetes_service_v1" "gateway" {
  metadata {
    name      = "ai-gateway"
    namespace = kubernetes_namespace_v1.lab.metadata[0].name
  }
  spec {
    selector = { app = "ai-gateway" }
    port {
      port        = 80
      target_port = "http"
    }
  }
}
