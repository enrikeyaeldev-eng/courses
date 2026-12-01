## Hint 1
```hcl
validation {
  condition     = can(regex("^[0-9]+\\.[0-9]+\\.[0-9]+$", var.image_tag))
  error_message = "image_tag must be a semantic version like 1.2.3."
}
```
`can(...)` turns "regex did not match" (an error) into `false`.

## Hint 2
`values = [yamlencode({ image = { tag = var.image_tag }, replicaCount = var.replicas, route = { enabled = true, hostname = var.hostname } })]`. Then, in the dev folder, run `terraform init` (it picks up the module) and `terraform apply`.

## Hint 3
Prod is a copy of dev's `main.tf` with four values changed. Each folder has its own `terraform.tfstate`, so destroying dev can never touch prod. That separation is the point of lab 8.3.
