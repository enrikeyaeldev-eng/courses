## Hint 1
ECR login: `aws ecr get-login-password --region "$REGION" | docker login --username AWS --password-stdin "${REPO%%/*}"`. `${REPO%%/*}` is the registry host. Build with `--platform linux/amd64` if you are on an Apple Silicon Mac.

## Hint 2
`data "aws_secretsmanager_secret_version" "api_key" { count = var.read_secret ? 1 : 0, secret_id = aws_secretsmanager_secret.api_key.id }`, then `kubernetes_secret_v1` with the same `count` and `data = { "api-key" = data.aws_secretsmanager_secret_version.api_key[0].secret_string }`.

## Hint 3
Chart value: `gateway = { apiKeySecret = { name = var.read_secret ? kubernetes_secret_v1.api_key[0].metadata[0].name : "" } }`. The gateway reads the key from that Secret and then requires `Authorization: Bearer <key>` on `/v1`.
