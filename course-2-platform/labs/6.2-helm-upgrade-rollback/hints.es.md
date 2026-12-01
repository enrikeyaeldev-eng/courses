## Pista 1
`helm get values lab62 -n lab-6-2` muestra con qué valores se instaló la revisión 1. Un upgrade con `-f` y sin `--reuse-values` vuelve a partir de los valores por defecto del chart, así que tu archivo debe contener todo lo que debe mantenerse, incluida la ruta.

## Pista 2
Vista previa: `helm upgrade lab62 "$CHART" -n lab-6-2 -f values-lab62.yaml --dry-run=server`, o `helm template … | kubectl diff -f -`. Upgrade seguro: `--rollback-on-failure --timeout 3m`. En Helm 4, `--rollback-on-failure` reemplaza a `--atomic` y activa `--wait`.

## Pista 3
Sin timeout, el paso 4 se queda esperando 5 minutos: agrega `--rollback-on-failure --timeout 60s`. Después, `helm history lab62 -n lab-6-2` muestra la revisión fallida y una nueva descrita como "Rollback to N".
