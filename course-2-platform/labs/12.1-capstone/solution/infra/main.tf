terraform {
  required_version = ">= 1.10"
  required_providers {
    kubernetes = {
      source  = "hashicorp/kubernetes"
      version = "~> 3.6"
    }
  }
  backend "kubernetes" {
    secret_suffix  = "capstone"
    namespace      = "tf-state"
    config_context = "kind-course" # config path comes from KUBE_CONFIG_PATH
  }
}

provider "kubernetes" {
  config_context = "kind-course" # config path comes from KUBE_CONFIG_PATH
}

variable "api_key" {
  description = "Gateway API key (from the CI variable GATEWAY_API_KEY)"
  type        = string
  sensitive   = true
  validation {
    condition     = length(var.api_key) >= 24
    error_message = "api_key must be at least 24 characters."
  }
}

resource "kubernetes_namespace_v1" "capstone" {
  metadata {
    name = "capstone"
    labels = {
      "course.platform/guardrails" = "enforced"
    }
  }
}

resource "kubernetes_resource_quota_v1" "capstone" {
  metadata {
    name      = "capstone"
    namespace = kubernetes_namespace_v1.capstone.metadata[0].name
  }
  spec {
    hard = {
      "requests.cpu"    = "2"
      "requests.memory" = "2Gi"
    }
  }
}

resource "kubernetes_secret_v1" "api_key" {
  metadata {
    name      = "gateway-api-key"
    namespace = kubernetes_namespace_v1.capstone.metadata[0].name
  }
  data = {
    "api-key" = var.api_key
  }
}

output "namespace" {
  value = kubernetes_namespace_v1.capstone.metadata[0].name
}
