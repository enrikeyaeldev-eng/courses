## Hint 1
Apply and watch: `kubectl apply -f workspace/3.1/` then `kubectl -n lab-3-1 get pods -w`. Each TODO is one value.

## Hint 2
The container listens on 8080. `targetPort: http` points at the container port *named* `http`. A Service selector is a map of labels: `selector: { app.kubernetes.io/name: ai-gateway }`.

## Hint 3
If pods are `ImagePullBackOff`, check the image name with `kubectl -n lab-3-1 describe pod`. If the Service has no endpoints: `kubectl -n lab-3-1 get endpointslices` and compare labels with `get pods --show-labels`.
