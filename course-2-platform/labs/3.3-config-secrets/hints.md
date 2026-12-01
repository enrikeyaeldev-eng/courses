## Hint 1
Generate YAML instead of typing it: `kubectl -n lab-3-3 create configmap gateway-config --from-literal=Mock__LatencyMs=50 ... --dry-run=client -o yaml > workspace/3.3/configmap.yaml`.

## Hint 2
`envFrom` loads *every* key of a ConfigMap as an environment variable. For a single variable from a Secret use `env: - name: Gateway__ApiKey  valueFrom: secretKeyRef: { name: gateway-api-key, key: api-key }`. Delete the four old `env` lines.

## Hint 3
Environment variables are read at process start: after changing a ConfigMap, run `kubectl -n lab-3-3 rollout restart deploy/ai-gateway`. To test: `kubectl -n lab-3-3 get secret gateway-api-key -o jsonpath='{.data.api-key}' | base64 -d`.
