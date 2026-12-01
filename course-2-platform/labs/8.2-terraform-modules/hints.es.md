## Pista 1
```hcl
validation {
  condition     = can(regex("^[0-9]+\\.[0-9]+\\.[0-9]+$", var.image_tag))
  error_message = "image_tag must be a semantic version like 1.2.3."
}
```
`can(...)` convierte "el regex no coincidió" (un error) en `false`.

## Pista 2
`values = [yamlencode({ image = { tag = var.image_tag }, replicaCount = var.replicas, route = { enabled = true, hostname = var.hostname } })]`. Luego, en la carpeta dev, ejecuta `terraform init` (toma el módulo) y `terraform apply`.

## Pista 3
Prod es una copia del `main.tf` de dev con cuatro valores cambiados. Cada carpeta tiene su propio `terraform.tfstate`, así que destruir dev nunca puede tocar prod. Esa separación es el tema del lab 8.3.
