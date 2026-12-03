## Pista 1
`terraform plan -refresh-only` lista lo que cambió fuera de Terraform sin proponer deshacer nada. Verás dos cambios. Lee las anotaciones del Deployment para saber quién cambió las réplicas y por qué.

## Pista 2
Para aceptar un cambio, edita el código para que coincida con la realidad (`default = 3`). Para revertir un cambio, deja el código igual y ejecuta `terraform apply`. En ambos casos, `terraform plan` debe terminar con "No changes".
