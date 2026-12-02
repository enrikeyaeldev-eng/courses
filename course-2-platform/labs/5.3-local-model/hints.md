## Hint 1
Copy the volume pattern from lab 4.3: `volumeClaimTemplates` on the StatefulSet plus a `volumeMounts` entry with the same name. The PVC gets the name `models-ollama-0` and outlives the pod.

`field is immutable` on `volumeClaimTemplates`? A StatefulSet's claim templates cannot change after creation. Delete only the StatefulSet (`kubectl -n ollama delete sts ollama`; its PVCs stay) and apply again.

## Hint 2
The Job only talks to the server over HTTP (`OLLAMA_HOST`), and the server writes the model into its own volume. Follow the download with `kubectl -n ollama logs -f job/pull-model`.

## Hint 3
Gateway values: `gateway.provider: ollama`, `gateway.defaultModel: qwen2.5:0.5b`, `ollama.baseUrl: http://ollama.ollama.svc.cluster.local:11434`. On CPU, the first request loads the model and takes a while. That is why the route timeout is 300 s.
