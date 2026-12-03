# Lab 8.5 — drift. Someone changed the cluster by hand overnight. Find out what, then decide per change:
#   * ACCEPT it  → change the code to match reality (the change was right)
#   * REVERT it  → apply the code again (the change was wrong)
# Tools:  terraform plan -refresh-only   (what changed outside Terraform — changes nothing)
#         terraform plan                 (what apply would do to make reality match the code)
#         kubectl -n lab-8-5 get deploy ai-gateway -o yaml   (look for annotations explaining a change)
# Policy for this team: the on-call engineer's scaling decisions stand; cost-center labels are mandatory.
terraform {
  required_version = ">= 1.10"
  required_providers {
    kubernetes = {
      source  = "hashicorp/kubernetes"
      version = "~> 3.6"
    }
  }
  backend "kubernetes" {
    secret_suffix  = "lab85"
    namespace      = "tf-state"
    config_path    = "~/.kube/config"
    config_context = "kind-course"
  }
}

provider "kubernetes" {
  config_path    = pathexpand("~/.kube/config")
  config_context = "kind-course"
}

variable "replicas" {
  type    = number
  default = 3 # accepted drift: on-call scaled up during a traffic spike
}

resource "kubernetes_namespace_v1" "lab" {
  metadata {
    name   = "lab-8-5"
    labels = { "cost-center" = "platform" }
  }
}

resource "kubernetes_deployment_v1" "gateway" {
  metadata {
    name      = "ai-gateway"
    namespace = kubernetes_namespace_v1.lab.metadata[0].name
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
          image = "localhost:5001/ai-gateway:1.0.0"
        }
      }
    }
  }
  lifecycle {
    # Annotations written by people (kubectl annotate) are not Terraform's business.
    ignore_changes = [metadata[0].annotations]
  }
}
