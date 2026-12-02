## Pista 1
`gitlab-ci-local --preview` imprime el pipeline tal como lo vería GitLab, y lo valida contra el esquema de GitLab. Ejecútalo después de cada TODO. `gitlab-ci-local --list` muestra qué jobs se ejecutarían.

## Pista 2
```yaml
workflow:
  rules:
    - if: $CI_PIPELINE_SOURCE == "merge_request_event"
    - if: $CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH
    - if: $CI_COMMIT_TAG
```
Se crea un pipeline si alguna regla coincide. Si ninguna coincide, no se crea ningún pipeline.

## Pista 3
```yaml
  artifacts:
    when: always
    paths: [TestResults/]       # guarda el archivo (para descargarlo; gitlab-ci-local solo exporta paths)
    reports:
      junit: TestResults/junit.xml
```
`needs: []` significa "no depende de nada", así que el job arranca de inmediato en lugar de esperar a las etapas anteriores.
