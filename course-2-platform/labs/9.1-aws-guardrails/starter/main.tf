# Lab 9.1 — the FIRST thing you create in AWS: an alarm that emails you before costs get out of hand.
# AWS Budgets are free (the first two action-enabled budgets too). Budgets alert; they do not stop spending.
terraform {
  required_version = ">= 1.10"
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 6.74"
    }
  }
}

provider "aws" {
  region = "us-east-1" # Budgets is a global service; its API lives in us-east-1
}

variable "email" {
  description = "Where alerts go"
  type        = string
}

resource "aws_budgets_budget" "course" {
  name         = "course-budget"
  budget_type  = "COST"
  time_unit    = "MONTHLY"
  limit_amount = "10"
  limit_unit   = "USD"

  # TODO 1: email var.email when ACTUAL spend passes 50 % of the limit (US$5)
  # TODO 2: email var.email when FORECASTED spend passes 100 % (US$10) — the early warning
}
