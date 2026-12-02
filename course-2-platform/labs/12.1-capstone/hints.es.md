## Pista 1
Reutiliza tu trabajo: unit-tests y build/scan vienen de 7.2, el job de deploy de 7.4, e infra de 8.3. Pon el pipeline en verde un job a la vez: `gitlab-ci-local unit-tests`, luego `gitlab-ci-local build-image scan-image`, luego `gitlab-ci-local infra`, y luego `gitlab-ci-local --manual deploy deploy smoke`.

## Pista 2
En el job infra, `KUBE_CONFIG_PATH: $KUBE_CONFIG` hace que tanto el backend kubernetes como el provider lean la variable de tipo archivo, y `TF_VAR_api_key: $GATEWAY_API_KEY` alimenta la variable sensible. En el bloque backend, define solo `secret_suffix`, `namespace` y `config_context`.

## Pista 3
Despliega por digest: `--set image.repository=$IMAGE --set image.digest=$IMAGE_DIGEST`. El digest viene del reporte dotenv de build-image, así que incluye `build-image` en `needs`. Con el ResourceQuota del namespace, todo pod (incluido el pod de `helm test`) debe declarar requests. El chart ya lo hace.
