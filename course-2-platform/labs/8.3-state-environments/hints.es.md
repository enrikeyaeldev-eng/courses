## Pista 1
Orden: (1) `terraform init` y `terraform apply` con el starter tal cual, para que el estado quede local en `terraform.tfstate`. (2) Agrega el bloque `backend "kubernetes"`. (3) `terraform init -migrate-state` pregunta "copy existing state to the new backend?" y respondes yes. (4) `terraform plan` no muestra cambios. Hazlo en ambas carpetas.

## Pista 2
`kubectl -n tf-state get secrets,leases` muestra el Secret con el estado. Mientras un `terraform apply` espera tu "yes", aparece un Lease (el lock). Prueba a ejecutar `terraform plan` desde una segunda terminal en ese momento.

## Pista 3
`.gitignore`: `.terraform/`, `*.tfstate`, `*.tfstate.*`, `crash.log`. Sí debes commitear `.terraform.lock.hcl`: fija las versiones y checksums de los providers.
