terraform {
  required_version = ">= 1.10"
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 6.74"
    }
  }
  # State: local by default for the course (one learner, short-lived). For a team, use the S3 backend
  # with native locking (use_lockfile = true) — see the lesson. Never commit terraform.tfstate.
}

provider "aws" {
  region = var.region
  # Every resource gets these tags. "course aws leftovers" finds forgotten resources by the course tag.
  default_tags {
    tags = {
      course     = "platform-eng"
      managed-by = "terraform"
      owner      = var.owner
    }
  }
}
