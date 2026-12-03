## Hint 1
Inside the cluster, a Service is reachable at `<service>.<namespace>.svc.cluster.local`, so here `http://lgtm.observability.svc.cluster.local:4317`. Port 4317 is OTLP over gRPC; 4318 would be OTLP over HTTP. After changing the values, run `helm upgrade --install …` again, then `bash traffic.sh`.

## Hint 2
In Grafana (http://localhost:3300): open Explore, choose the Tempo data source, then Search. Set Service Name to ai-gateway-lab101 and Status to error, and run the query. Click a trace, and copy the Trace ID from the top of the panel.

## Hint 3
Nothing shows up? Metrics are exported in batches (up to 60 s) and Tempo needs a moment to index. Check the app's side with `kubectl -n lab-10-1 logs deploy/lab101-ai-gateway`. Confirm the endpoint with `kubectl -n lab-10-1 get deploy lab101-ai-gateway -o yaml | grep -A1 OTEL`. The image is chiseled, so it has no shell for `kubectl exec … env`.
