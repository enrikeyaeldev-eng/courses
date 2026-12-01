## Pista 1
Primero reproduce las dos fallas (la lección tiene los dos comandos curl). Un `504` exactamente a los 10 s es el borde (edge), no la app. Un stream que se corta al ejecutar `kubectl -n lab-5-1 rollout restart deploy/ai-gateway` es el pod siendo eliminado.

## Pista 2
Ruta: `timeouts: { request: 120s }` en la regla. Pod: `terminationGracePeriodSeconds: 90` en el spec del pod, variable `Gateway__ShutdownTimeoutSeconds=75` y `lifecycle: { preStop: { sleep: { seconds: 5 } } }` en el contenedor.

## Pista 3
¿Por qué preStop? Quitar un pod de los endpoints y enviarle SIGTERM ocurren *en paralelo*. La pausa corta mantiene al pod atendiendo hasta que el Gateway deja de mandarle peticiones nuevas; luego el drenado deja terminar los streams existentes.
