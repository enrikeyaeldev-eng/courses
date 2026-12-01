## Pista 1
Observa qué pasa con el starter: `kubectl -n lab-4-1 get pods -w` y `kubectl -n lab-4-1 describe pod ...` → los Events dicen "Liveness probe failed ... will be restarted". La app necesita ~25 s; la sonda le da 10.

## Pista 2
Un `startupProbe` desactiva liveness y readiness hasta que tiene éxito. Presupuesto = `periodSeconds × failureThreshold` (p. ej. 2 × 30 = 60 s). Readiness → `/readyz`, liveness → `/healthz`.

## Pista 3
Orden de apagado: el Pod se marca terminando → corre preStop (sleep 5) → SIGTERM → la app drena hasta ShutdownTimeout → SIGKILL al cumplirse terminationGracePeriodSeconds. Así que grace (45) > preStop (5) + drenado (30). Los reinicios de intentos anteriores cuentan: tras arreglarlo, `kubectl -n lab-4-1 rollout restart deploy/ai-gateway`.
