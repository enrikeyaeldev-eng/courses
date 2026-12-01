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

data "aws_secretsmanager_secret_version" "api_key" {
  count     = var.read_secret ? 1 : 0
  secret_id = aws_secretsmanager_secret.api_key.id
}

resource "kubernetes_namespace_v1" "gateway" {
  metadata {
    name = "gateway"
  }
}

resource "kubernetes_secret_v1" "api_key" {
  count = var.read_secret ? 1 : 0
  metadata {
    name      = "gateway-api-key"
    namespace = kubernetes_namespace_v1.gateway.metadata[0].name
  }
  data = {
    "api-key" = data.aws_secretsmanager_secret_version.api_key[0].secret_string
  }
}

resource "helm_release" "gateway" {
  name             = "gateway"
  namespace        = kubernetes_namespace_v1.gateway.metadata[0].name
  create_namespace = false
  chart            = "${path.module}/chart/ai-gateway"
  wait             = true
  timeout          = 300
  values = [yamlencode({
    image   = { repository = var.image_repository, tag = "1.0.0" }
    gateway = { apiKeySecret = { name = var.read_secret ? kubernetes_secret_v1.api_key[0].metadata[0].name : "" } }
  })]
}
