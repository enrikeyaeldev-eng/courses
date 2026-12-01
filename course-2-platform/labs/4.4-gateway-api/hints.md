## Hint 1
The API group is `gateway.networking.k8s.io/v1`. `kubectl explain gateway.spec.listeners` and `kubectl explain httproute.spec` show every field with docs, offline.

## Hint 2
Gateway: `spec: { gatewayClassName: traefik, listeners: [ { name: http, protocol: HTTP, port: 8000, allowedRoutes: { namespaces: { from: All } } } ] }`. The route's `parentRefs` must name the Gateway *and* its namespace.

## Hint 3
404 from Traefik means no route matched the Host header. `kubectl -n lab-4-4 describe httproute ai-gateway` → Status shows Accepted/ResolvedRefs and the reason when not.
