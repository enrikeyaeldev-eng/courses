#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
NS=lab-11-2; S="$(cd "$(dirname "$0")" && pwd)/samples"
k apply --server-side -f "$COURSE_ROOT/platform/guardrails/policies.yaml" >/dev/null
ensure_ns $NS; k label ns $NS course.platform/guardrails=enforced --overwrite >/dev/null

section "Your guardrail (image-policy.yaml)"
if k create --dry-run=client -f image-policy.yaml >/dev/null 2>&1 && grep -q 'kind: ValidatingAdmissionPolicy' image-policy.yaml; then
  k apply --server-side --force-conflicts -f image-policy.yaml >/dev/null 2>&1 && pass "policy applied" || fail "the cluster rejected image-policy.yaml" "kubectl apply --server-side -f image-policy.yaml"
else
  k delete validatingadmissionpolicybinding course-image-policy --ignore-not-found >/dev/null 2>&1
  k delete validatingadmissionpolicy course-image-policy --ignore-not-found >/dev/null 2>&1
  fail "image-policy.yaml contains no policy yet" "TODO in image-policy.yaml"
fi
tc=$(k get validatingadmissionpolicy course-image-policy -o jsonpath='{.status.typeChecking.expressionWarnings[*].warning}' 2>/dev/null)
[ -z "$tc" ] || fail "CEL type-check warning: $tc"
sleep 2  # policies take a moment to become active
try() { k apply --dry-run=server -f "$S/$1.yaml" 2>&1; }
o=$(try latest-tag); case "$o" in *course-image-policy*latest*) pass "rejects :latest";; *) fail "an image with :latest was not rejected by course-image-policy (with a message mentioning latest)";; esac
o=$(try no-tag);     case "$o" in *course-image-policy*) pass "rejects an image without a tag";; *) fail "an image without tag or digest was accepted";; esac
o=$(try good);       case "$o" in *"server dry run"*) pass "accepts a versioned image";; *) fail "a correct manifest (image :1.0.0) was rejected: $(printf '%s' "$o" | head -1 | cut -c1-160)" "Your rule is too strict";; esac
o=$(try digest-ok);  case "$o" in *"server dry run"*) pass "accepts an image pinned by digest";; *) fail "an image pinned by digest was rejected" "repo@sha256:… is the safest form";; esac

section "The AI-generated manifests, fixed"
o=$(k apply --dry-run=server -f ai-generated/ 2>&1); rc=$?
[ $rc = 0 ] && pass "kubectl apply --dry-run=server passes every guardrail" || fail "still rejected: $(printf '%s' "$o" | grep -m1 -Eo 'denied request: .*' | cut -c1-180)" "Fix one message at a time"
grep -Eq 'value: *"?sk-' ai-generated/*.yaml && grep -q 'kind: Deployment' ai-generated/*.yaml && ! grep -q 'kind: Secret' ai-generated/*.yaml \
  && fail "the API key is still a literal in the Deployment" "Move it into a Secret and use valueFrom.secretKeyRef"
[ $rc = 0 ] && { k apply -f ai-generated/ >/dev/null 2>&1; }
wait_until 120 deployment_available $NS ai-gateway 2 && pass "the fixed app runs (2 pods Ready)" || fail "the fixed app does not become Ready" "kubectl -n $NS describe pods"
ref=$(k -n $NS get deploy ai-gateway -o jsonpath='{.spec.template.spec.containers[0].env[?(@.name=="Gateway__ApiKey")].valueFrom.secretKeyRef.name}' 2>/dev/null)
[ -n "$ref" ] && pass "the API key still reaches the app, from Secret $ref (intent kept)" || fail "Gateway__ApiKey no longer comes from a Secret" "Keep the intent: the app still needs its key"
finish
