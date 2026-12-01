## Pista 1
`kubectl -n lab-3-2 get pods` da un STATUS por pod. Cada estado apunta a una herramienta distinta: `ImagePullBackOff` → `kubectl describe pod` (Events), `CrashLoopBackOff` → `kubectl logs --previous`, Running pero inalcanzable → revisa el Service.

## Pista 2
`chat`: lee la etiqueta de la imagen carácter por carácter. `rag`: la línea del log dice qué configuración falta; agrégala o usa el proveedor mock. `edge`: `kubectl -n lab-3-2 get endpointslices` muestra un Service vacío; compara su selector con las etiquetas de los pods.

## Pista 3
Arreglos: etiqueta `1.0.0` (cero, no la letra O); `Gateway__Provider: mock`; selector del Service `app: edge`. Edita broken.yaml y vuelve a aplicarlo.
