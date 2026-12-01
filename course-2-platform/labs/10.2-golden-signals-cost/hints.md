## Hint 1
Errors: `sum by (service_name) (rate(gateway_llm_requests_total{outcome="error"}[5m])) / sum by (service_name) (rate(gateway_llm_requests_total[5m]))`. Both sides must keep the same labels, or the division matches nothing. Try each query in Grafana → Explore → Prometheus first.

## Hint 2
p95: `histogram_quantile(0.95, sum by (le, service_name) (rate(gen_ai_client_operation_duration_seconds_bucket[5m])))`. Keep `le`, because the function needs the bucket boundaries. Cost per hour: `sum by (service_name) (rate(gateway_cost_USD_total[5m])) * 3600`.

## Hint 3
Alert: `expr: gateway:cost_usd:per_hour > 0.5`, `for: 10m`, `labels: { severity: page }`. In the tests, `'0+0.01x30'` adds US$0.01 every minute, which is US$0.60 per hour. Expected alerts must list the labels exactly (`severity` plus `service_name`). If your rule has annotations, `exp_annotations` must match them too.
