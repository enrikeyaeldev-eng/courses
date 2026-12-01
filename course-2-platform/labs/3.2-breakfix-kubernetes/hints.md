## Hint 1
`kubectl -n lab-3-2 get pods` gives a STATUS per pod. Each status points to a different tool: `ImagePullBackOff` → `kubectl describe pod` (Events), `CrashLoopBackOff` → `kubectl logs --previous`, Running-but-unreachable → look at the Service.

## Hint 2
`chat`: read the image tag character by character. `rag`: the log line says which setting is missing — either provide it or use the mock provider. `edge`: `kubectl -n lab-3-2 get endpointslices` shows an empty service; compare its selector with the pod labels.

## Hint 3
Fixes: tag `1.0.0` (zero, not the letter O); `Gateway__Provider: mock`; Service selector `app: edge`. Edit broken.yaml and re-apply it.
