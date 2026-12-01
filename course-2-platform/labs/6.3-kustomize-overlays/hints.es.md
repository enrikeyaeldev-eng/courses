## Pista 1
Ejecuta `kubectl kustomize overlays/dev` después de cada TODO. Imprime el YAML final sin tocar el clúster. `namespace: lab-6-3-dev` asigna el namespace a todos los objetos, y `namespace.yaml` también debe estar en `resources:` para que el namespace se cree.

## Pista 2
`replicas: [{ name: ai-gateway, count: 1 }]`. Para el ConfigMap, repite el nombre del generador con `behavior: merge` y lista solo la clave que cambia. El sufijo hash cambia cuando cambia el contenido, así que los pods se reinician solos.

## Pista 3
Hostname: un patch JSON6902 (`op: replace`, `path: /spec/hostnames/0`) con `target: { kind: HTTPRoute, name: ai-gateway }`. Límite de memoria: un patch strategic-merge que nombra el Deployment y el contenedor `gateway`, con solo `resources.limits.memory`. Los contenedores se combinan por nombre, así que no se pierde nada más.
