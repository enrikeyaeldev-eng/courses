## Pista 1
```yaml
  syncPolicy:
    automated: { prune: true, selfHeal: true }
    syncOptions: [CreateNamespace=true]
```
Sin `automated`, Argo CD solo *reporta* el drift ("OutOfSync") y espera a que alguien haga clic en Sync.

## Pista 2
Si la app queda en "Unknown" o ComparisonError, el problema es el repositorio: `kubectl -n argocd get secret course-charts -o yaml`, y los logs del repo-server `kubectl -n argocd logs deploy/argocd-repo-server`. Desde dentro del clúster, el registry es `course-registry:5000`, no `localhost:5001`.
