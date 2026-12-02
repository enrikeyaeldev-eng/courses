## Hint 1
```yaml
  syncPolicy:
    automated: { prune: true, selfHeal: true }
    syncOptions: [CreateNamespace=true]
```
Without `automated`, Argo CD only *reports* drift ("OutOfSync") and waits for someone to click Sync.

## Hint 2
If the app is stuck in "Unknown" or ComparisonError, the repository is the problem: `kubectl -n argocd get secret course-charts -o yaml`, and the repo-server logs `kubectl -n argocd logs deploy/argocd-repo-server`. From inside the cluster, the registry is `course-registry:5000`, not `localhost:5001`.
