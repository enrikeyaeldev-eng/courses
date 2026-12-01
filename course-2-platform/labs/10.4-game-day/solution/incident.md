# Incident: AI gateway outage (game day)

## Summary
After the 02:50 deploy the gateway was unreachable through the edge and, once reachable, not ready. Four independent configuration faults combined. Service was restored at 03:41 by correcting the memory limit, the vector-store URL, the Qdrant Service selector and the HTTPRoute port.

## Impact
All chat and document-search requests through lab104.localhost failed for about 50 minutes.

## Timeline
- 03:12 page received
- 03:15 `kubectl get pods` — gateway pods in CrashLoopBackOff, `describe` shows OOMKilled
- 03:21 memory limit raised to 192Mi — pods start but stay NotReady
- 03:26 `/readyz` reports vector_store unreachable; ConfigMap points to port 6334 (gRPC) instead of 6333
- 03:31 still unreachable: `kubectl get endpointslices` shows the qdrant Service has no endpoints — selector `app: qdrant-db` vs pod label `app: qdrant`
- 03:36 gateway Ready; the edge still returns errors; HTTPRoute status ResolvedRefs=False — backend port 8080, Service port is 80
- 03:41 route fixed; chat and RAG round trip verified

## Root causes
- Memory limit 40Mi is below the .NET gateway's working set → OOMKilled (`kubectl describe pod`, Last State: OOMKilled).
- `VectorStore__Url` used Qdrant's gRPC port 6334; the gateway speaks REST on 6333 (`/readyz` body).
- Qdrant Service selector did not match the StatefulSet's pod labels → no endpoints (`kubectl get endpointslices -l kubernetes.io/service-name=qdrant`).
- HTTPRoute referenced Service port 8080; the Service exposes 80 (`kubectl describe httproute`, ResolvedRefs=False).

## What went well
- Readiness probe kept a half-working gateway out of rotation instead of serving errors.
- `/readyz` explained exactly which dependency was failing.

## Action items
- Set memory requests/limits from measured usage; add a CI check that rejects limits below 128Mi for .NET services (guardrails, lab 11.2).
- Deploy with the Helm chart (lab 6.1), which derives Service selectors and route ports from one place.
- Add a post-deploy smoke test (`helm test`) to the pipeline so a broken route fails the deploy, not the customers.
- Alert on `kube_deployment_status_replicas_available` < desired for 5 minutes.
