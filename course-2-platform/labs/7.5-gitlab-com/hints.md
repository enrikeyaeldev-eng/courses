## Hint 1
Push your local repo: create an empty project on GitLab.com, then `git remote set-url origin https://gitlab.com/<you>/ai-gateway.git` and `git push -u origin main`. Shared runners need a one-time identity check. If you prefer not to do it, register your own runner (`gitlab-runner` in Docker) as shown in the lesson.

## Hint 2
build-image: `image: docker:29-cli`, `services: [docker:29-dind]`, `DOCKER_TLS_CERTDIR: "/certs"`. Log in with `echo "$CI_JOB_TOKEN" | docker login -u "$CI_REGISTRY_USER" --password-stdin "$CI_REGISTRY"`.

## Hint 3
Trivy reads `TRIVY_USERNAME` and `TRIVY_PASSWORD` to pull from a private registry. Use `$CI_REGISTRY_USER` and `$CI_JOB_TOKEN`, never a personal token.
