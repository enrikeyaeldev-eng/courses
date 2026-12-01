## Pista 1
```yaml
.dotnet:
  image: mcr.microsoft.com/dotnet/sdk:10.0
  cache:
    key: { files: [gateway/src/Gateway/Gateway.csproj, gateway/tests/Gateway.Tests/Gateway.Tests.csproj] }
    paths: [.nuget/packages]
```
Luego agrega `extends: .dotnet` a los jobs. La clave es un hash de esos archivos, así que una nueva versión de un paquete produce una caché nueva.

## Pista 2
`docker inspect --format '{{index .RepoDigests 0}}' $IMAGE:$CI_COMMIT_SHORT_SHA` imprime `repo@sha256:…` después del push. Escribe `IMAGE_DIGEST=sha256:…` en `image.env` y agrega `artifacts: { reports: { dotenv: image.env } }`. Los jobs siguientes reciben `$IMAGE_DIGEST` como variable.

## Pista 3
`trivy image --image-src docker --exit-code 1 --severity HIGH,CRITICAL --ignore-unfixed $IMAGE:$CI_COMMIT_SHORT_SHA`. `--exit-code 1` es lo que convierte el escaneo en una compuerta. promote-image: `needs: [scan-image, build-image]` (build-image aporta el dotenv) más `rules: [{ if: $CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH }]`.
