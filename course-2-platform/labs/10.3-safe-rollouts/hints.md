## Hint 1
Zero downtime needs all of these together: more than one pod; `maxUnavailable: 0`, so a ready pod is removed only after its replacement is ready; `maxSurge: 1`, so there is room for that replacement; and a `preStop` sleep, so the edge stops sending traffic to a pod before it shuts down. `minReadySeconds` catches pods that pass readiness once and then crash.

## Hint 2
A PodDisruptionBudget only limits *voluntary* disruptions: drains, evictions and cluster upgrades. It does nothing against crashes. With 3 replicas and `minAvailable: 2`, one eviction is allowed and a second is refused until the replacement is ready.

## Hint 3
`helm rollback lab103 -n lab-10-3 --wait --timeout 3m`. Without a revision number, Helm goes back to the previous revision. `kubectl rollout undo` would also work, but then Helm's record no longer matches the cluster: the next `helm upgrade` would compute its diff from the wrong starting point.
