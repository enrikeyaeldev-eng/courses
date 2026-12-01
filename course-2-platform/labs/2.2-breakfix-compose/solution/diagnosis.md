# Diagnosis
## Problem 1
- Symptom: curl localhost:8080 → connection reset / empty reply.
- Evidence: docker compose ps shows 0.0.0.0:8080->80/tcp; logs say "Now listening on: http://[::]:8080".
- Cause: the port mapping targets container port 80, but the app listens on 8080.
## Problem 2
- Symptom: /readyz returns 503 "qdrant unreachable: Connection refused (localhost:6333)".
- Evidence: curl -s localhost:8080/readyz
- Cause: inside the gateway container, localhost is the gateway itself. Use the service name: http://qdrant:6333.
