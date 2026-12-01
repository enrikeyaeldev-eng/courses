## Pista 1
`clusterIP: None` va en el `spec` del Service. `volumeClaimTemplates` va al nivel del `spec` del StatefulSet (hermano de `template`), y el contenedor necesita su `volumeMounts` correspondiente.

## Pista 2
Algunos campos son inmutables. Si `kubectl apply` se queja, borra y vuelve a crear: `kubectl -n lab-4-3 delete svc qdrant` / `delete sts qdrant` (los PVC se quedan a menos que los borres, a propósito).

## Pista 3
Revisa el almacenamiento: `kubectl -n lab-4-3 get pvc,pv`. Cada pod de un StatefulSet recibe su propio PVC llamado `<plantilla>-<statefulset>-<ordinal>`, p. ej. `data-qdrant-0`.
