#!/usr/bin/env bash
set -eu
CHART="$COURSE_ROOT/platform/charts/ai-gateway"
NS=lab-6-2
# Step 1 — preview: render server-side and diff against the live objects
helm template lab62 "$CHART" -n "$NS" -f values-lab62.yaml | kubectl --context kind-course diff -n "$NS" -f - || true
# Step 2 — upgrade, wait for readiness, roll back on failure
helm upgrade lab62 "$CHART" -n "$NS" -f values-lab62.yaml --rollback-on-failure --timeout 3m
# Step 3 — chart tests
helm test lab62 -n "$NS"
# Step 4 — the bad release rolls itself back
helm upgrade lab62 "$CHART" -n "$NS" -f values-lab62.yaml --set chaos.failReadiness=true --rollback-on-failure --timeout 60s || true
# Step 5 — history
helm history lab62 -n "$NS"
