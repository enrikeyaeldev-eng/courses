#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need git gitlab-ci-local rsync docker jq helm "$TF"
need_cluster
gp_init "$PWD"
S=services/hello

section "Onboarded with the golden path"
[ -f $S/deploy/main.tf ] && pass "scaffolded services/hello" || bail "no services/hello/deploy/main.tf" "Step 1 — bash platform/golden-path/scaffold.sh hello 1.0.0"
grep -q 'platform/golden-path/terraform/web-service' $S/deploy/main.tf && pass "deploys through the platform's Terraform module" || fail "services/hello/deploy does not use the golden-path module"
[ -f $S/Dockerfile ] && pass "the Dockerfile lives in services/hello/" || fail "no services/hello/Dockerfile" "Step 2"
find services -name '*.yaml' -path '*templates*' 2>/dev/null | grep -q . && fail "you wrote chart templates — the golden path should have made that unnecessary" || pass "no hand-written Kubernetes YAML"
p=$(ci_preview)
[ "$(printf '%s' "$p" | jq -r '[keys[] | select(. == "build-hello" or . == "scan-hello")] | length')" = 2 ] \
  && pass "pipeline has build-hello and scan-hello from the CI template" || fail "the pipeline has no build-hello/scan-hello" "Step 1 adds the include; check .gitlab-ci.yml"

section "Built and scanned"
registry_has lab111/hello 1.0.0 || glci build-hello scan-hello > .gitlab-ci-local-run.log 2>&1
registry_has lab111/hello 1.0.0 && pass "localhost:5001/lab111/hello:1.0.0 exists" || fail "image lab111/hello:1.0.0 not in the registry" "Step 3 — gitlab-ci-local build-hello scan-hello"

section "Running"
[ -d $S/deploy/.terraform ] && st=$($TF -chdir=$S/deploy state list 2>/dev/null) || st=""
printf '%s\n' "$st" | grep -q 'module.service.helm_release.service' && pass "Terraform manages the release" || fail "no Terraform state for services/hello/deploy" "Step 4"
wait_until 90 sh -c "curl -s -H 'Host: hello.localhost' http://127.0.0.1:8088/ | grep -q 'hello from the golden path'" \
  && pass "http://hello.localhost:8088 answers" || fail "hello.localhost does not answer" "kubectl -n hello get pods,httproute"
[ "$(k -n hello get pdb hello -o jsonpath='{.spec.minAvailable}' 2>/dev/null)" = 1 ] && pass "…with a PodDisruptionBudget you did not have to write"
[ "$(k -n hello get deploy hello -o jsonpath='{.spec.template.spec.containers[0].securityContext.readOnlyRootFilesystem}' 2>/dev/null)" = true ] && pass "…and a hardened security context you did not have to write"

section "Platform as a product"
[ -f feedback.md ] && [ "$(wc -w < feedback.md | tr -d ' ')" -ge 25 ] && pass "feedback.md written" || fail "feedback.md missing or too short" "Step 5 — one pain point, one improvement"
finish
