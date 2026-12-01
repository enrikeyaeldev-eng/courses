## Hint 1
`helm get values lab62 -n lab-6-2` shows what revision 1 was installed with. An upgrade with `-f` and no `--reuse-values` starts again from the chart defaults, so your file must contain everything that should stay, including the route.

## Hint 2
Preview: `helm upgrade lab62 "$CHART" -n lab-6-2 -f values-lab62.yaml --dry-run=server`, or `helm template … | kubectl diff -f -`. Upgrade safely: `--rollback-on-failure --timeout 3m`. In Helm 4, `--rollback-on-failure` replaces `--atomic` and turns on `--wait`.

## Hint 3
Step 4 hangs for 5 minutes without a timeout: add `--rollback-on-failure --timeout 60s`. Then `helm history lab62 -n lab-6-2` shows the failed revision and a new one described as "Rollback to N".
