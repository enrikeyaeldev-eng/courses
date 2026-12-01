#!/usr/bin/env bash
# Lab 6.4 — kapp treats a set of files as ONE application: it shows a diff, waits for readiness,
# and deletes objects you removed from the files (kubectl apply never does that).
set -eu
CTX=kind-course

# Step 1 — TODO: deploy version 1 = app/ + old/ as kapp application "lab64", app record in namespace lab-6-4.
#          (kapp deploy -a … -n … -f … -f … --kubeconfig-context $CTX --yes)

# Step 2 — TODO: deploy version 2 = app/ only. Show the changes before applying them (--diff-changes).
#          Watch kapp delete legacy-config — the step most "kubectl apply" pipelines forget.

# Step 3 — TODO: list what the application owns (kapp inspect) and its change history (kapp app-change list).
