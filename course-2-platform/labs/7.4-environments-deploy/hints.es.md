## Pista 1
```yaml
  environment:
    name: staging
    url: http://staging.lab74.localhost:8088
  rules:
    - if: $CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH
```
En GitLab.com, el environment aparece en Operate → Environments, con un enlace a la URL y un historial de despliegues.

## Pista 2
En producción, pon `when: manual` *dentro* de la regla: `- if: $CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH` y en la línea siguiente `when: manual`. Agrega `needs: [deploy-staging]` para que producción solo pueda seguir a un despliegue correcto en staging.

## Pista 3
`resource_group: production` hace que GitLab ponga en cola los jobs de despliegue simultáneos de ese grupo en lugar de ejecutarlos en paralelo. Dos pipelines compitiendo en un `helm upgrade` son una causa clásica de releases rotos.
