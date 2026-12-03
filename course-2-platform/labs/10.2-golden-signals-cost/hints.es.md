## Pista 1
Errores: `sum by (service_name) (rate(gateway_llm_requests_total{outcome="error"}[5m])) / sum by (service_name) (rate(gateway_llm_requests_total[5m]))`. Ambos lados deben conservar las mismas labels, o la división no empareja nada. Prueba primero cada consulta en Grafana → Explore → Prometheus.

## Pista 2
p95: `histogram_quantile(0.95, sum by (le, service_name) (rate(gen_ai_client_operation_duration_seconds_bucket[5m])))`. Conserva `le`, porque la función necesita los límites de los buckets. Costo por hora: `sum by (service_name) (rate(gateway_cost_USD_total[5m])) * 3600`.

## Pista 3
Alerta: `expr: gateway:cost_usd:per_hour > 0.5`, `for: 10m`, `labels: { severity: page }`. En los tests, `'0+0.01x30'` suma US$0.01 cada minuto, es decir US$0.60 por hora. Las alertas esperadas deben listar las labels exactas (`severity` más `service_name`). Si tu regla tiene annotations, `exp_annotations` también debe coincidir con ellas.
