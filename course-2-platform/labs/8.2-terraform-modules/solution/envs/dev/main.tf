# DEV — its own root module, its own state. Run from this folder: terraform init / plan / apply
terraform {
  required_version = ">= 1.10"
  required_providers {
    helm = {
      source  = "hashicorp/helm"
      version = "~> 3.3"
    }
  }
}

provider "helm" {
  kubernetes = {
    config_path    = pathexpand("~/.kube/config")
    config_context = "kind-course"
  }
}

module "gateway" {
  source     = "../../modules/ai-gateway"
  name       = "gateway"
  namespace  = "lab-8-2-dev"
  image_tag  = "1.1.0"
  replicas   = 1
  hostname   = "dev.lab82.localhost"
  chart_path = "${path.root}/../../chart/ai-gateway"
}

output "url" {
  value = module.gateway.url
}
