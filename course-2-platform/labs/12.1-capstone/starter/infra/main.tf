# Capstone infrastructure — see REQUIREMENTS.md.
# Inside CI, KUBE_CONFIG_PATH points at the kubeconfig file (both the backend and the provider read it).
terraform {
  required_version = ">= 1.10"
  required_providers {
    kubernetes = {
      source  = "hashicorp/kubernetes"
      version = "~> 3.6"
    }
  }
  # TODO: backend "kubernetes"
}

# TODO: provider, variable "api_key" (sensitive), namespace, quota, secret
