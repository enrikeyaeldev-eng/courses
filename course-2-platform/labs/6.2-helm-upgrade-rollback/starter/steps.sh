#!/usr/bin/env bash
# Lab 6.2 — the commands you ran, in order. The checker reads the release history, so run them for real:
#   bash steps.sh
set -eu
CHART="$COURSE_ROOT/platform/charts/ai-gateway"
NS=lab-6-2

# Step 1 — TODO: show what will change, without changing anything. (helm diff is a plugin; Helm 4 has
#          "helm upgrade --dry-run=server" built in; "helm template … | kubectl diff -f -" also works.)

# Step 2 — TODO: upgrade release lab62 with values-lab62.yaml. Make Helm wait until the pods are Ready
#          and roll back by itself if they never get Ready. (Helm 4 renamed --atomic.)

# Step 3 — TODO: run the chart's tests against the release.

# Step 4 — a bad release: readiness never succeeds. Make this upgrade roll back automatically
#          within 60 seconds instead of hanging. Keep "|| true": the upgrade is supposed to fail.
helm upgrade lab62 "$CHART" -n "$NS" -f values-lab62.yaml --set chaos.failReadiness=true || true

# Step 5 — TODO: print the release history. Which revision is live now, and why?
