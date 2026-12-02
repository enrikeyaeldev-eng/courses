## Pista 1
Copia el patrón de volumen del lab 4.3: `volumeClaimTemplates` en el StatefulSet más una entrada en `volumeMounts` con el mismo nombre. El PVC recibe el nombre `models-ollama-0` y sobrevive al pod.

¿`field is immutable` en `volumeClaimTemplates`? Las plantillas de volumen de un StatefulSet no se pueden cambiar después de crearlo. Borra solo el StatefulSet (`kubectl -n ollama delete sts ollama`; sus PVC se quedan) y aplica de nuevo.

## Pista 2
El Job solo habla con el servidor por HTTP (`OLLAMA_HOST`), y el servidor escribe el modelo en su propio volumen. Sigue la descarga con `kubectl -n ollama logs -f job/pull-model`.

## Pista 3
Values del gateway: `gateway.provider: ollama`, `gateway.defaultModel: qwen2.5:0.5b`, `ollama.baseUrl: http://ollama.ollama.svc.cluster.local:11434`. En CPU, la primera petición carga el modelo y tarda un rato. Por eso el timeout de la ruta es de 300 s.
