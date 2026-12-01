## Hint 1
One `docker build` can apply several tags: `-t localhost:5001/ai-gateway:1.3.0 -t localhost:5001/ai-gateway:1.3`. Then push each tag.

## Hint 2
List what the registry holds: `curl http://localhost:5001/v2/ai-gateway/tags/list`. The digest is printed by `docker push` and stored in `docker inspect ... RepoDigests`.

## Hint 3
Write only the `sha256:...` part into digest.txt: `docker inspect --format '{{index .RepoDigests 0}}' localhost:5001/ai-gateway:1.3.0 | cut -d@ -f2 > digest.txt` (run it before you move the 1.3 tag).
