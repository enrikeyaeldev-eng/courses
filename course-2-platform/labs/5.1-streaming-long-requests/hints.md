## Hint 1
Reproduce both failures first (the lesson has the two curl commands). A `504` after exactly 10 s is the edge, not the app. A stream that stops when you run `kubectl -n lab-5-1 rollout restart deploy/ai-gateway` is the pod being killed.

## Hint 2
Route: `timeouts: { request: 120s }` on the rule. Pod: `terminationGracePeriodSeconds: 90` on the pod spec, env `Gateway__ShutdownTimeoutSeconds=75`, and `lifecycle: { preStop: { sleep: { seconds: 5 } } }` on the container.

## Hint 3
Why preStop? Removing a pod from endpoints and sending it SIGTERM happen *in parallel*. The short sleep keeps the pod serving until the Gateway has stopped sending it new requests; the drain then lets existing streams finish.
