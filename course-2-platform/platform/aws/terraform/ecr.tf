# ECR: US$0.10 per GB-month. force_delete lets "terraform destroy" remove a repo that still has images.
resource "aws_ecr_repository" "gateway" {
  name                 = "${var.name}/ai-gateway"
  image_tag_mutability = "IMMUTABLE" # a tag can never point to different bytes later (lab 1.3)
  force_delete         = true

  image_scanning_configuration {
    scan_on_push = true
  }
}

resource "aws_ecr_lifecycle_policy" "gateway" {
  repository = aws_ecr_repository.gateway.name
  policy = jsonencode({
    rules = [{
      rulePriority = 1
      description  = "keep only the 10 newest images"
      selection    = { tagStatus = "any", countType = "imageCountMoreThan", countNumber = 10 }
      action       = { type = "expire" }
    }]
  })
}
