## Pista 1
Primero ejecuta cada herramienta por separado. `terraform fmt -recursive` corrige el formato; lee `git diff` para ver qué cambió. Luego corrige los dos hallazgos de tflint sobre `debug`: la variable no se usa, así que bórrala en lugar de darle un tipo.

## Pista 2
En un archivo `.tftest.hcl`, los bloques `run` se ejecutan en orden y cada uno es un plan o un apply. Con `mock_provider "helm" {}` no se contacta nada. `helm_release.gateway.values[0]` es un string YAML, así que `yamldecode(...)` te da un objeto sobre el cual hacer asserts.

## Pista 3
```hcl
run "rejects_latest_tag" {
  command = plan
  variables { image_tag = "latest" }
  expect_failures = [var.image_tag]
}
```
El checker además muta tu módulo (fija el hostname en el código) y espera que tus tests fallen.
