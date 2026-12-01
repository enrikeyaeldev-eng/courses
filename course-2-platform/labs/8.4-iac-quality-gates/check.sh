#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need "$TF" tflint docker jq
M=modules/ai-gateway
[ -d "$M" ] || bail "missing $M" "course start 8.4"

section "Each gate, run by the checker"
(cd $M && $TF fmt -check -recursive >/dev/null 2>&1) && pass "fmt" || fail "fmt: files are not formatted" "$TF fmt -recursive (then read the diff to learn the style)"
(cd $M && $TF init -backend=false -input=false >/dev/null 2>&1 && $TF validate -no-color >/dev/null 2>&1) && pass "validate" || fail "validate failed" "cd $M && $TF validate"
grep -Eq 'preset *= *"all"' $M/.tflint.hcl 2>/dev/null && pass ".tflint.hcl uses the \"all\" preset" || fail ".tflint.hcl does not enable preset \"all\"" "TODO 1"
out=$(cd $M && tflint --init >/dev/null 2>&1; tflint --format compact 2>&1); rc=$?
[ $rc = 0 ] && pass "tflint: no issues" || fail "tflint: $(printf '%s\n' "$out" | grep -c ':') issue(s) — first: $(printf '%s\n' "$out" | grep -m1 ':' | cut -c1-140)" "cd $M && tflint"
drun -v "$PWD/$M:/src:ro" aquasec/trivy:0.76.2 config --quiet --exit-code 1 --severity HIGH,CRITICAL /src >/dev/null 2>&1 && pass "trivy config: no HIGH/CRITICAL misconfigurations" || fail "trivy config found HIGH/CRITICAL issues" "docker run --rm -v \"\$PWD/$M:/src\" aquasec/trivy:0.76.2 config /src"

section "Tests (terraform test with a mock provider)"
T=$M/tests/gateway.tftest.hcl
grep -q '^mock_provider "helm"' $T 2>/dev/null && pass "the helm provider is mocked (no cluster, no cost)" || fail "no mock_provider \"helm\" in $T" "TODO 2"
grep -Eq 'expect_failures *= *\[ *var\.image_tag *\]' $T 2>/dev/null && pass "a test proves image_tag=\"latest\" is rejected" || fail "no run with expect_failures = [var.image_tag]" "TODO 2"
[ "$(grep -c 'assert *{' $T 2>/dev/null)" -ge 3 ] && pass "at least 3 assertions" || fail "fewer than 3 assert blocks" "TODO 2"
res=$(cd $M && $TF test -no-color 2>&1); rc=$?
np=$(printf '%s' "$res" | sed -n 's/.*Success! \([0-9]*\) passed.*/\1/p; s/.* \([0-9]*\) passed, [0-9]* failed.*/\1/p' | head -1)
[ $rc = 0 ] && [ "${np:-0}" -ge 2 ] && pass "$TF test: ${np} runs passed" || fail "$TF test failed or found < 2 runs" "cd $M && $TF test"

# Mutation check: a test suite that passes when the code is wrong is not testing anything.
tmp=$(mktemp -d); cp -R $M/. "$tmp/"; rm -rf "$tmp/.terraform"
sed -i.bak 's/hostname = var.hostname/hostname = "hardcoded.localhost"/' "$tmp/main.tf"
if (cd "$tmp" && $TF init -backend=false -input=false >/dev/null 2>&1 && $TF test -no-color >/dev/null 2>&1); then
  fail "your tests still pass when the module ignores var.hostname" "Assert on route.hostname — TODO 2"
else pass "your tests catch a broken module (mutation test)"; fi
rm -rf "$tmp"

section "The gate script"
bash gate.sh >/dev/null 2>&1 && pass "bash gate.sh passes" || fail "bash gate.sh fails" "TODO 3 — run it and read where it stops"
for w in fmt validate tflint trivy test; do grep -q "$w" gate.sh || fail "gate.sh does not run $w" "TODO 3"; done
finish
