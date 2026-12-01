## Pista 1
Login en ECR: `aws ecr get-login-password --region "$REGION" | docker login --username AWS --password-stdin "${REPO%%/*}"`. `${REPO%%/*}` es el host del registry. Construye con `--platform linux/amd64` si usas una Mac con Apple Silicon.

## Pista 2
`data "aws_secretsmanager_secret_version" "api_key" { count = var.read_secret ? 1 : 0, secret_id = aws_secretsmanager_secret.api_key.id }`, luego `kubernetes_secret_v1` con el mismo `count` y `data = { "api-key" = data.aws_secretsmanager_secret_version.api_key[0].secret_string }`.

## Pista 3
Valor del chart: `gateway = { apiKeySecret = { name = var.read_secret ? kubernetes_secret_v1.api_key[0].metadata[0].name : "" } }`. El gateway lee la clave de ese Secret y luego exige `Authorization: Bearer <clave>` en `/v1`.
