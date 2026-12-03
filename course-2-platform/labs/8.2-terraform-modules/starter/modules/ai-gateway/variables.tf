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
  # TODO 1: validation — must look like MAJOR.MINOR.PATCH (regex), so "latest" is rejected.
}

variable "replicas" {
  description = "Number of pods"
  type        = number
  default     = 2
  # TODO 2: validation — between 1 and 10.
}

variable "hostname" {
  description = "Hostname for the HTTPRoute on the shared edge Gateway"
  type        = string
}

variable "chart_path" {
  description = "Path to the ai-gateway chart"
  type        = string
}
