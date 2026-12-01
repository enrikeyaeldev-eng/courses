variable "region" {
  description = "AWS region. us-east-2 (Ohio) is usually among the cheapest."
  type        = string
  default     = "us-east-2"
}

variable "owner" {
  description = "Your name or handle, written into the owner tag"
  type        = string
}

variable "name" {
  description = "Prefix for every resource name"
  type        = string
  default     = "course"
}

variable "kubernetes_version" {
  description = "EKS Kubernetes version (null = the newest EKS offers; check: aws eks describe-cluster-versions)"
  type        = string
  default     = null
}

variable "node_instance_type" {
  description = "Worker node size. t3.small (2 vCPU, 2 GiB) is the cheapest that fits the gateway + system pods."
  type        = string
  default     = "t3.small"
}

variable "node_count" {
  description = "Number of worker nodes"
  type        = number
  default     = 2
  validation {
    condition     = var.node_count >= 1 && var.node_count <= 3
    error_message = "1–3 nodes: this is a learning cluster, every node costs money per hour."
  }
}

variable "admin_principal_arn" {
  description = "IAM user/role ARN that gets cluster-admin through an EKS access entry (aws sts get-caller-identity)"
  type        = string
}
