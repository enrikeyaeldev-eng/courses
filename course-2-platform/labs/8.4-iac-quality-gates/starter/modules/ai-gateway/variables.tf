# The module's interface. Good modules fail at PLAN time with a clear message, not at 3 a.m. in the cluster.

variable "name" {
  description = "Helm release name"
  type        = string
}

variable "namespace" {
  description = "Namespace to install into (created if missing)"
  type        = string
}

variable "image_tag" {
  description = "Gateway image tag, a semantic version such as 1.1.0"
  type        = string
  validation {
    condition     = can(regex("^[0-9]+\\.[0-9]+\\.[0-9]+$", var.image_tag))
    error_message = "image_tag must be a semantic version like 1.2.3 (no \"latest\": you could not tell what runs)."
  }
}

variable "replicas" {
  description = "Number of pods"
  type        = number
  default     = 2
  validation {
    condition     = var.replicas >= 1 && var.replicas <= 10
    error_message = "replicas must be between 1 and 10."
  }
}

variable "hostname" {
  description = "Hostname for the HTTPRoute on the shared edge Gateway"
  type        = string
}

variable "chart_path" {
  description = "Path to the ai-gateway chart"
  type        = string
}

variable "debug" {
  description = "Left over from an experiment"
  default     = false
}
