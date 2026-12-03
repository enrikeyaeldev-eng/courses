variable "image" {
  description = "Container image of the gateway"
  type        = string
  default     = "localhost:5001/ai-gateway:1.0.0"
}

variable "replicas" {
  description = "Number of gateway pods"
  type        = number
  default     = 2
}
