## Pista 1
El grupo de la API es `gateway.networking.k8s.io/v1`. `kubectl explain gateway.spec.listeners` y `kubectl explain httproute.spec` muestran cada campo con su documentación, sin internet.

## Pista 2
Gateway: `spec: { gatewayClassName: traefik, listeners: [ { name: http, protocol: HTTP, port: 8000, allowedRoutes: { namespaces: { from: All } } } ] }`. Los `parentRefs` de la ruta deben nombrar el Gateway *y* su namespace.

## Pista 3
Un 404 de Traefik significa que ninguna ruta coincidió con el encabezado Host. `kubectl -n lab-4-4 describe httproute ai-gateway` → Status muestra Accepted/ResolvedRefs y el motivo cuando falla.
