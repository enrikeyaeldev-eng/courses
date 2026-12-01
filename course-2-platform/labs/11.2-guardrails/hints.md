## Hint 1
`kubectl apply --dry-run=server -f ai-generated/` sends the manifests through admission control, guardrails included, without creating anything. It reports the first failing rule of each object. Fix it and run again. The full rule set is in `platform/guardrails/policies.yaml`.

## Hint 2
The fixes, in order: a real version tag; `resources` with memory request and limit; a `readinessProbe`; pod `securityContext.runAsNonRoot: true`; container `allowPrivilegeEscalation: false` with no `privileged`; no `hostPath`; the API key in a `Secret` referenced with `valueFrom.secretKeyRef`; and a ClusterIP Service (expose it later with an HTTPRoute).

## Hint 3
Your policy's CEL: `object.spec.template.spec.containers.all(c, c.image.contains('@') || (c.image.split('/')[c.image.split('/').size() - 1].contains(':') && !c.image.endsWith(':latest')))`. Only the last path segment counts, because `localhost:5001/...` already contains a colon (the port).
