## Pista 1
Dentro del clúster, un Service se alcanza en `<servicio>.<namespace>.svc.cluster.local`, así que aquí `http://lgtm.observability.svc.cluster.local:4317`. El puerto 4317 es OTLP sobre gRPC; 4318 sería OTLP sobre HTTP. Después de cambiar los values, vuelve a ejecutar `helm upgrade --install …` y luego `bash traffic.sh`.

## Pista 2
En Grafana (http://localhost:3300): abre Explore, elige el data source Tempo y luego Search. Pon Service Name en ai-gateway-lab101 y Status en error, y ejecuta la consulta. Haz clic en una traza y copia el Trace ID de la parte superior del panel.

## Pista 3
¿No aparece nada? Las métricas se exportan por lotes (hasta 60 s) y Tempo necesita un momento para indexar. Revisa el lado de la app con `kubectl -n lab-10-1 logs deploy/lab101-ai-gateway`. Confirma el endpoint con `kubectl -n lab-10-1 get deploy lab101-ai-gateway -o yaml | grep -A1 OTEL`. La imagen es chiseled, así que no tiene shell para `kubectl exec … env`.
