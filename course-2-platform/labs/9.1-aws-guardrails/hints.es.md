## Pista 1
Cada bloque `notification { … }` lleva `comparison_operator = "GREATER_THAN"`, `threshold` (un número), `threshold_type = "PERCENTAGE"`, `notification_type` (`ACTUAL` o `FORECASTED`) y `subscriber_email_addresses = [var.email]`.

## Pista 2
`terraform apply -var email=tu@ejemplo.com`. AWS no envía un correo de confirmación para las alertas de presupuesto, así que revisa el presupuesto en la consola de Billing → Budgets.
