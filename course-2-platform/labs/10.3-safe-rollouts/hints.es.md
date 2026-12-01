## Pista 1
Cero caídas necesita todo esto junto: más de un pod; `maxUnavailable: 0`, para que un pod listo solo se quite cuando su reemplazo esté listo; `maxSurge: 1`, para que haya lugar para ese reemplazo; y un `preStop` con sleep, para que el edge deje de enviar tráfico a un pod antes de que se apague. `minReadySeconds` atrapa pods que pasan readiness una vez y luego fallan.

## Pista 2
Un PodDisruptionBudget solo limita las interrupciones *voluntarias*: drains, evictions y upgrades del clúster. No hace nada contra los crashes. Con 3 réplicas y `minAvailable: 2`, se permite una eviction y la segunda se rechaza hasta que el reemplazo esté listo.

## Pista 3
`helm rollback lab103 -n lab-10-3 --wait --timeout 3m`. Sin número de revisión, Helm vuelve a la revisión anterior. `kubectl rollout undo` también funcionaría, pero entonces el registro de Helm ya no coincide con el clúster: el siguiente `helm upgrade` calcularía su diff desde un punto de partida equivocado.
