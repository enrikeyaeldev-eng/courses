## Hint 1
Run `kubectl kustomize overlays/dev` after each TODO. It prints the final YAML without touching the cluster. `namespace: lab-6-3-dev` sets the namespace on every object, and `namespace.yaml` must also be in `resources:` so the namespace gets created.

## Hint 2
`replicas: [{ name: ai-gateway, count: 1 }]`. For the ConfigMap, repeat the generator name with `behavior: merge` and list only the key that changes. The hash suffix changes whenever the content changes, so pods roll automatically.

## Hint 3
Hostname: a JSON6902 patch (`op: replace`, `path: /spec/hostnames/0`) with `target: { kind: HTTPRoute, name: ai-gateway }`. Memory limit: a strategic-merge patch that names the Deployment and the container `gateway`, with only `resources.limits.memory`. Containers are merged by name, so nothing else is lost.
