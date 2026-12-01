## Hint 1
Watch what happens with the starter: `kubectl -n lab-4-1 get pods -w` and `kubectl -n lab-4-1 describe pod ...` → Events show "Liveness probe failed ... will be restarted". The app needs ~25 s; the probe gives it 10.

## Hint 2
A `startupProbe` disables liveness and readiness until it succeeds. Budget = `periodSeconds × failureThreshold` (e.g. 2 × 30 = 60 s). Readiness → `/readyz`, liveness → `/healthz`.

## Hint 3
Shutdown order: Pod marked terminating → preStop runs (sleep 5) → SIGTERM → app drains up to ShutdownTimeout → SIGKILL at terminationGracePeriodSeconds. So grace (45) > preStop (5) + drain (30). Restarts from earlier attempts count: `kubectl -n lab-4-1 rollout restart deploy/ai-gateway` after fixing.
