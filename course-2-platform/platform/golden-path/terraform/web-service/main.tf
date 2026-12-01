terraform {
  required_version = ">= 1.10"
  required_providers {
    helm = {
      source  = "hashicorp/helm"
      version = "~> 3.3"
    }
  }
}

variable "name" {
  description = "Service name: lowercase letters, digits and dashes (it becomes the release, Deployment and Service name)"
  type        = string
  validation {
    condition     = can(regex("^[a-z][a-z0-9-]{1,30}[a-z0-9]$", var.name))
    error_message = "name must be a DNS label: 3-32 lowercase letters, digits or dashes."
  }
}

variable "image_repository" {
  description = "Image repository, e.g. localhost:5001/lab111/hello"
  type        = string
}

variable "version_tag" {
  description = "Image tag to run: a semantic version produced by the pipeline"
  type        = string
  validation {
    condition     = can(regex("^[0-9]+\\.[0-9]+\\.[0-9]+$", var.version_tag))
    error_message = "version_tag must be a semantic version like 1.0.0."
  }
}

variable "domain" {
  description = "DNS suffix; the service gets <name>.<domain>"
  type        = string
  default     = "localhost"
}

variable "replicas" {
  description = "Pods (2+ keeps the PodDisruptionBudget meaningful)"
  type        = number
  default     = 2
  validation {
    condition     = var.replicas >= 2 && var.replicas <= 10
    error_message = "replicas must be 2-10 on the golden path (1 replica = downtime on every deploy)."
  }
}

variable "probe_path" {
  description = "HTTP path that answers 200 when the service is healthy"
  type        = string
  default     = "/"
}

resource "helm_release" "service" {
  name             = var.name
  namespace        = var.name
  create_namespace = true
  chart            = "${path.module}/../../chart/web-service"
  wait             = true
  timeout          = 180
  values = [yamlencode({
    image        = { repository = var.image_repository, tag = var.version_tag }
    replicaCount = var.replicas
    probePath    = var.probe_path
    route        = { hostname = "${var.name}.${var.domain}" }
  })]
}

output "url" {
  description = "Where the service answers through the edge Gateway"
  value       = "http://${var.name}.${var.domain}:8088"
}
