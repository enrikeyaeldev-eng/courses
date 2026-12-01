## Pista 1
Genera el YAML en vez de escribirlo: `kubectl -n lab-3-3 create configmap gateway-config --from-literal=Mock__LatencyMs=50 ... --dry-run=client -o yaml > workspace/3.3/configmap.yaml`.

## Pista 2
`envFrom` carga *todas* las claves de un ConfigMap como variables de entorno. Para una sola variable desde un Secret usa `env: - name: Gateway__ApiKey  valueFrom: secretKeyRef: { name: gateway-api-key, key: api-key }`. Borra las cuatro líneas `env` anteriores.

## Pista 3
Las variables de entorno se leen al arrancar el proceso: después de cambiar un ConfigMap ejecuta `kubectl -n lab-3-3 rollout restart deploy/ai-gateway`. Para probar: `kubectl -n lab-3-3 get secret gateway-api-key -o jsonpath='{.data.api-key}' | base64 -d`.
