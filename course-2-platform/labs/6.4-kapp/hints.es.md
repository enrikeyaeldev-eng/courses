## Pista 1
`kapp deploy -a lab64 -n lab-6-4 -f app/ -f old/ --kubeconfig-context kind-course --yes`. Aquí `-n` es donde kapp guarda su registro de la app. Los objetos conservan el namespace escrito en sus archivos.

## Pista 2
La versión 2 es el mismo comando con solo `-f app/` y `--diff-changes`. En el diff, kapp marca `legacy-config` como `delete`. `kubectl apply -f app/` lo habría dejado ahí para siempre.

## Pista 3
`kapp inspect -a lab64 -n lab-6-4 --kubeconfig-context kind-course` lista lo que la app posee. `kapp app-change list …` muestra el historial.
