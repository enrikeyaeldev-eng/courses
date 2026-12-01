## Pista 1
Empieza por la evidencia: `kubectl -n lab-5-2 describe pod -l app=inference`. El último Event lista cada razón por la que el scheduler rechazó el nodo, como "untolerated taint" o "Insufficient example.com/gpu". Corrige una razón a la vez.

## Pista 2
Compara con el nodo: `kubectl describe node course-control-plane` muestra las Labels, los Taints y, en Capacity/Allocatable, `example.com/gpu: 1`. Tu pod necesita un `nodeSelector` que coincida con la label y una entrada en `tolerations` que coincida con el taint (key, value, effect).

## Pista 3
`resources.limits["example.com/gpu"]: 1`. Los recursos extendidos son números enteros, no se pueden sobrecomprometer y nunca se comparten entre pods. Después, el checker lanza un segundo pod con GPU, que debe quedarse en Pending.
