## Hint 1
Work from the outside in, one layer at a time. Pods: `kubectl -n lab-10-4 get pods`, then `describe` (Last State, Events). Then readiness: `kubectl -n lab-10-4 port-forward deploy/ai-gateway 18080:8080`, then `curl localhost:18080/readyz`, whose body names the failing dependency. Then Services: `kubectl -n lab-10-4 get endpointslices`. Then the edge: `kubectl -n lab-10-4 describe httproute ai-gateway`. Write down the time of each finding.

## Hint 2
There are four faults, and each one hides the next. Fixing one and seeing a *different* error is progress. A pod that is OOMKilled needs a bigger memory limit (try 192Mi). A ConfigMap change only reaches running pods after a restart: `kubectl -n lab-10-4 rollout restart deploy/ai-gateway`.

## Hint 3
A Service without endpoints has a selector that matches no pod labels. In an HTTPRoute, `backendRefs.port` is the *Service* port, not the container port. In the incident summary, each fix becomes a root cause, with the command that proved it.
