## Pista 1
Ejecuta todo desde `workspace/11.1/`: `bash platform/golden-path/scaffold.sh hello 1.0.0` y luego `mv incoming/hello/Dockerfile services/hello/`. Mira qué cambió el scaffold: `git status` y `git diff`.

## Pista 2
`gitlab-ci-local build-hello scan-hello` construye y escanea la imagen. Luego `terraform -chdir=services/hello/deploy init` y `terraform -chdir=services/hello/deploy apply`. Si el plan falla una validación, lee el mensaje: las reglas del módulo son las opiniones de la plataforma.

## Pista 3
Cuenta cuántos comandos necesitaste. Ese número, y lo que te confundió, es el feedback que necesita el equipo de plataforma. Escríbelo mientras está fresco.
