## Pista 1
Aplica y observa: `kubectl apply -f workspace/3.1/` y luego `kubectl -n lab-3-1 get pods -w`. Cada TODO es un solo valor.

## Pista 2
El contenedor escucha en 8080. `targetPort: http` apunta al puerto del contenedor *llamado* `http`. El selector de un Service es un mapa de etiquetas: `selector: { app.kubernetes.io/name: ai-gateway }`.

## Pista 3
Si los pods están en `ImagePullBackOff`, revisa el nombre de la imagen con `kubectl -n lab-3-1 describe pod`. Si el Service no tiene endpoints: `kubectl -n lab-3-1 get endpointslices` y compara las etiquetas con `get pods --show-labels`.
