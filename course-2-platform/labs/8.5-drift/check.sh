#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need "$TF"
need_cluster
[ -d .terraform ] || $TF init -input=false >/dev/null 2>&1

section "Reconciled"
$TF plan -input=false -detailed-exitcode -no-color >/dev/null 2>&1; rc=$?
[ $rc = 0 ] && pass "plan: code, state and cluster agree" || fail "plan still wants changes (exit $rc)" "Decide per change: edit the code or apply."
r=$(k -n lab-8-5 get deploy ai-gateway -o jsonpath='{.spec.replicas}' 2>/dev/null)
[ "$r" = 3 ] && pass "3 replicas kept (the on-call change was accepted)" || fail "replicas is ${r:-?}; the on-call change should stand" "Change the code, not the cluster."
grep -Eq 'default *= *3' main.tf && pass "the code now says 3" || fail "main.tf still says 2" "Accepting drift means updating the code."
[ "$(k get ns lab-8-5 -o jsonpath='{.metadata.labels.cost-center}' 2>/dev/null)" = platform ] && pass "cost-center label restored" || fail "namespace lab-8-5 has no cost-center label" "terraform apply reverts it"
[ "$(k -n lab-8-5 get deploy ai-gateway -o jsonpath='{.metadata.annotations.course\.platform/changed-by}' 2>/dev/null)" != "" ] && pass "the on-call annotation survived (ignore_changes)"

section "Drift report"
grep -q TODO drift.md && fail "drift.md still has TODO rows" "One row per change: what, accept/revert, why." || pass "drift.md filled in"
grep -Eiq 'replica' drift.md && grep -Eiq 'cost-center|label' drift.md && pass "both changes are explained" || fail "drift.md should cover the replicas and the label"
finish
