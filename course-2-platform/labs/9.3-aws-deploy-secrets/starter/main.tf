terraform {
  required_version = ">= 1.10"
  required_providers {
    aws        = { source = "hashicorp/aws", version = "~> 6.74" }
    kubernetes = { source = "hashicorp/kubernetes", version = "~> 3.6" }
    helm       = { source = "hashicorp/helm", version = "~> 3.3" }
  }
}

variable "region" { type = string }
variable "image_repository" { type = string }
variable "read_secret" {
  description = "false on the first apply (the secret has no value yet)"
  type        = bool
  default     = false
}

provider "aws" {
  region = var.region
  default_tags {
    tags = { course = "platform-eng", managed-by = "terraform" }
  }
}

provider "kubernetes" {
  config_path    = pathexpand("~/.kube/config")
  config_context = "course-eks"
}

provider "helm" {
  kubernetes = {
    config_path    = pathexpand("~/.kube/config")
    config_context = "course-eks"
  }
}

# The secret's "box" is infrastructure (Terraform). Its VALUE is not (CLI, step 3).
resource "aws_secretsmanager_secret" "api_key" {
  name                    = "course/gateway-api-key"
  recovery_window_in_days = 0 # delete immediately on destroy — otherwise the name stays reserved for 7-30 days
}

# TODO 1: when var.read_secret is true, read the current value
#         (data "aws_secretsmanager_secret_version", count = var.read_secret ? 1 : 0)
# TODO 2: a kubernetes_secret_v1 "gateway-api-key" in namespace "gateway" with key "api-key" = that value
#         (create the namespace too). Note: the value now ALSO sits in the Terraform state — the lesson
#         shows how External Secrets / the Secrets Store CSI driver avoid that.

resource "helm_release" "gateway" {
  name             = "gateway"
  namespace        = "gateway"
  create_namespace = true
  chart            = "${path.module}/chart/ai-gateway"
  wait             = true
  timeout          = 300
  values = [yamlencode({
    image = { repository = var.image_repository, tag = "1.0.0" }
    # TODO 3: gateway.apiKeySecret.name = the Kubernetes secret's name (only when read_secret is true)
  })]
}
