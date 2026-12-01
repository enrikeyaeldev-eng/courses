## Pista 1
Sube tu repo local: crea un proyecto vacío en GitLab.com y luego `git remote set-url origin https://gitlab.com/<tu-usuario>/ai-gateway.git` y `git push -u origin main`. Los runners compartidos piden una verificación de identidad única. Si prefieres no hacerla, registra tu propio runner (`gitlab-runner` en Docker) como se muestra en la lección.

## Pista 2
build-image: `image: docker:29-cli`, `services: [docker:29-dind]`, `DOCKER_TLS_CERTDIR: "/certs"`. Inicia sesión con `echo "$CI_JOB_TOKEN" | docker login -u "$CI_REGISTRY_USER" --password-stdin "$CI_REGISTRY"`.

## Pista 3
Trivy lee `TRIVY_USERNAME` y `TRIVY_PASSWORD` para descargar de un registry privado. Usa `$CI_REGISTRY_USER` y `$CI_JOB_TOKEN`, nunca un token personal.
