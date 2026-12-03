terraform {
  required_version = ">= 1.10"
  required_providers {
    kubernetes = {
      source  = "hashicorp/kubernetes"
      version = "~> 3.6"
    }
  }
  # TODO: store this environment's state in the cluster (backend "kubernetes"):
  #   secret_suffix  = "lab83-dev"      → Secret tfstate-default-lab83-dev
  #   namespace      = "tf-state"
  #   config_path    = "~/.kube/config"
  #   config_context = "kind-course"
  # Backends cannot use variables or functions — literal values only.
}

provider "kubernetes" {
  config_path    = pathexpand("~/.kube/config")
  config_context = "kind-course"
}

resource "kubernetes_namespace_v1" "env" {
  metadata {
    name   = "lab-8-3-dev"
    labels = { "course.platform/env" = "dev" }
  }
}

resource "kubernetes_config_map_v1" "platform" {
  metadata {
    name      = "platform-settings"
    namespace = kubernetes_namespace_v1.env.metadata[0].name
  }
  data = {
    environment = "dev"
  }
}
