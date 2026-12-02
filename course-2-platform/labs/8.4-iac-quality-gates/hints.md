## Hint 1
Run each tool alone first. `terraform fmt -recursive` fixes formatting; read `git diff` to see what it changed. Then fix tflint's two findings about `debug`: the variable is unused, so delete it rather than give it a type.

## Hint 2
In a `.tftest.hcl` file, `run` blocks run in order and each one is a plan or an apply. With `mock_provider "helm" {}`, nothing is contacted. `helm_release.gateway.values[0]` is a YAML string, so `yamldecode(...)` gives you an object to assert on.

## Hint 3
```hcl
run "rejects_latest_tag" {
  command = plan
  variables { image_tag = "latest" }
  expect_failures = [var.image_tag]
}
```
The checker also mutates your module (it hard-codes the hostname) and expects your tests to fail.
