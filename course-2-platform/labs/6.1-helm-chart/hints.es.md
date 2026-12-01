## Pista 1
Después de cada cambio, ejecuta `helm template t ./ai-gateway --set replicaCount=3 | grep replicas`: es tu ciclo de feedback más rápido y no necesita clúster. Pon `{{ .Values.replicaCount }}` dentro de `{{- if not .Values.autoscaling.enabled }} … {{- end }}`.

## Pista 2
El helper de la imagen necesita dos ramas: `{{- if .Values.image.digest }}` → `printf "%s@%s" repo digest`; si no, `printf "%s:%s" repo (default .Chart.AppVersion .Values.image.tag)`. Luego, en el Deployment: `image: {{ include "ai-gateway.image" . | quote }}`.

## Pista 3
Probes: `{{- with .Values.probes.readiness }}{{- if .enabled }}` y luego `readinessProbe: { httpGet: { path: {{ .path }}, port: http }, periodSeconds: …, failureThreshold: … }`. Dentro de `with`, el punto `.` son los valores de esa probe; usa `$` para llegar al nivel superior.

## Pista 4
HTTPRoute: empieza con `{{- if .Values.route.enabled }}` y `{{- if not .Values.route.hostname }}{{ fail "route.hostname is required" }}{{ end }}`. Para `backendRefs.name`, usa `{{ include "ai-gateway.fullname" . }}`, igual que el Service. Instala con el comando que imprime el checker.
