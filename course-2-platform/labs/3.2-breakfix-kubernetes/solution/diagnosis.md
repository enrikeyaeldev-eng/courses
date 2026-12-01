# Diagnosis — one line per service: status you saw → command that revealed the cause → cause
- chat: ImagePullBackOff → kubectl describe pod (Events: "not found") → image tag typo 1.0.O (letter O)
- rag:  CrashLoopBackOff → kubectl logs --previous → "Provider is 'ollama' but Ollama:BaseUrl is not set"
- edge: pods Running but Service has no endpoints → kubectl get endpointslices / get pods --show-labels → selector typo "egde"
