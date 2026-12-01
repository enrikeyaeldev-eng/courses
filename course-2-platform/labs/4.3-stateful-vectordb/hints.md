## Hint 1
`clusterIP: None` goes under the Service `spec`. `volumeClaimTemplates` sits at the StatefulSet `spec` level (sibling of `template`), and the container needs a matching `volumeMounts` entry.

## Hint 2
Some fields are immutable. If `kubectl apply` complains, delete and recreate: `kubectl -n lab-4-3 delete svc qdrant` / `delete sts qdrant` (PVCs stay unless you delete them — on purpose).

## Hint 3
Check storage: `kubectl -n lab-4-3 get pvc,pv`. Each pod of a StatefulSet gets its own PVC named `<template>-<statefulset>-<ordinal>`, e.g. `data-qdrant-0`.
