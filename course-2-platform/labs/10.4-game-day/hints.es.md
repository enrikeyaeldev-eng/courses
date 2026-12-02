## Pista 1
Trabaja de afuera hacia adentro, una capa a la vez. Pods: `kubectl -n lab-10-4 get pods` y luego `describe` (Last State, Events). Después readiness: `kubectl -n lab-10-4 port-forward deploy/ai-gateway 18080:8080` y luego `curl localhost:18080/readyz`; el body nombra la dependencia que falla. Después los Services: `kubectl -n lab-10-4 get endpointslices`. Después el edge: `kubectl -n lab-10-4 describe httproute ai-gateway`. Anota la hora de cada hallazgo.

## Pista 2
Hay cuatro fallas, y cada una esconde a la siguiente. Corregir una y ver un error *distinto* es progreso. Un pod con OOMKilled necesita un límite de memoria mayor (prueba 192Mi). Un cambio en un ConfigMap solo llega a los pods en ejecución después de reiniciarlos: `kubectl -n lab-10-4 rollout restart deploy/ai-gateway`.

## Pista 3
Un Service sin endpoints tiene un selector que no coincide con las labels de ningún pod. En un HTTPRoute, `backendRefs.port` es el puerto del *Service*, no el del contenedor. En el resumen del incidente, cada corrección se convierte en una causa raíz, con el comando que la demostró.
