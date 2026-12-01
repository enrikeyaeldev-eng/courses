## Pista 1
Un solo `docker build` puede aplicar varias etiquetas: `-t localhost:5001/ai-gateway:1.3.0 -t localhost:5001/ai-gateway:1.3`. Luego haz push de cada etiqueta.

## Pista 2
Lista lo que tiene el registro: `curl http://localhost:5001/v2/ai-gateway/tags/list`. El digest lo imprime `docker push` y se guarda en `docker inspect ... RepoDigests`.

## Pista 3
Escribe solo la parte `sha256:...` en digest.txt: `docker inspect --format '{{index .RepoDigests 0}}' localhost:5001/ai-gateway:1.3.0 | cut -d@ -f2 > digest.txt` (hazlo antes de mover la etiqueta 1.3).
