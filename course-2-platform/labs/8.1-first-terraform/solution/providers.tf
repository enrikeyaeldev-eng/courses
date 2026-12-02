terraform {
  required_version = ">= 1.10"
  required_providers {
    kubernetes = {
      source  = "hashicorp/kubernetes"
      version = "~> 3.6"
    }
  }
}

# Talks to the course cluster only — never to whatever your current kubectl context is.
provider "kubernetes" {
  config_path    = pathexpand("~/.kube/config")
  config_context = "kind-course"
}
