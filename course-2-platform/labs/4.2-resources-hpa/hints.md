## Hint 1
`resources:` sits under the container, next to `ports:`. `kubectl -n lab-4-2 describe hpa ai-gateway` explains in plain words why it cannot compute a metric.

## Hint 2
Generate the HPA: `kubectl -n lab-4-2 autoscale deployment ai-gateway --min=2 --max=5 --cpu=70% --dry-run=client -o yaml > workspace/4.2/hpa.yaml` (older kubectl: `--cpu-percent=70`).

## Hint 3
Utilisation is measured against the *request*. With `cpu: 100m` requested and 70 % target, the HPA adds pods when the average pod uses more than 70m CPU. Watch it: `kubectl -n lab-4-2 get hpa -w`.
