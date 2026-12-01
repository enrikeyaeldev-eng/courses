## Hint 1
Run `helm template t ./ai-gateway --set replicaCount=3 | grep replicas` after every change: it is your fastest feedback loop, and it needs no cluster. `{{ .Values.replicaCount }}` inside `{{- if not .Values.autoscaling.enabled }} … {{- end }}`.

## Hint 2
The image helper needs two branches: `{{- if .Values.image.digest }}` → `printf "%s@%s" repo digest`; otherwise `printf "%s:%s" repo (default .Chart.AppVersion .Values.image.tag)`. Then in the Deployment: `image: {{ include "ai-gateway.image" . | quote }}`.

## Hint 3
Probes: `{{- with .Values.probes.readiness }}{{- if .enabled }}` then `readinessProbe: { httpGet: { path: {{ .path }}, port: http }, periodSeconds: …, failureThreshold: … }`. Inside `with`, the dot `.` is the probe's values; use `$` to reach the top level.

## Hint 4
HTTPRoute: start with `{{- if .Values.route.enabled }}` and `{{- if not .Values.route.hostname }}{{ fail "route.hostname is required" }}{{ end }}`. For `backendRefs.name`, use `{{ include "ai-gateway.fullname" . }}`, the same as the Service. Install with the command that the checker prints.
