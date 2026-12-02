#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need git gitlab-ci-local rsync docker jq helm
ci_repo_init
T=templates/container-image.yml
[ -f "$T" ] || bail "missing $T" "course start 7.3"

section "The template's interface (spec:inputs)"
spec=$(awk '/^---/{exit} {print}' "$T" | yaml2json -)
s() { printf '%s' "$spec" | jq -r "$1" 2>/dev/null; }
[ "$(s '.spec.inputs.name | type')" = object ] && [ "$(s '.spec.inputs.name | has("default")')" = false ] \
  && pass "input 'name' is required (no default)" || fail "input 'name' missing or has a default" "TODO 1"
[ "$(s '.spec.inputs.context.default')" = . ] && pass "input 'context' defaults to ." || fail "input 'context' should default to \".\"" "TODO 1"
[ "$(s '.spec.inputs.severity.default')" = HIGH,CRITICAL ] && [ "$(s '.spec.inputs.severity.options | length')" = 3 ] \
  && pass "input 'severity' has a default and allowed options" || fail "input 'severity' needs default HIGH,CRITICAL and 3 options" "TODO 1"
body=$(awk 'f{print} /^---/{f=1}' "$T")
printf '%s' "$body" | grep -q 'ai-gateway' && fail "the template still hard-codes ai-gateway" "TODO 2" || pass "no hard-coded image name left in the template"

section "The pipeline that results (gitlab-ci-local --preview)"
p=$(ci_preview)
[ -n "$p" ] || bail "the pipeline does not parse" "gitlab-ci-local --preview"
q() { printf '%s' "$p" | jq -r "$1" 2>/dev/null; }
[ "$(q '[keys[] | select(test("^(build|scan)-"))] | sort | join(" ")')" = "build-ai-gateway build-hello scan-ai-gateway scan-hello" ] \
  && pass "two includes → jobs build/scan for ai-gateway and hello" || fail "expected jobs build-ai-gateway, scan-ai-gateway, build-hello, scan-hello (got: $(q '[keys[]|select(test("^(build|scan)-"))]|join(" ")'))" "TODO 3 and 4"
q '.["build-ai-gateway"].script[] | select(test("docker build"))' | grep -Eq ' gateway/?$' && pass "ai-gateway builds from context gateway" || fail "ai-gateway context is not gateway" "TODO 3"
q '.["scan-hello"].script | join(" ")' | grep -q -- '--severity CRITICAL ' && pass "hello is scanned with severity CRITICAL" || fail "hello's scan does not use severity CRITICAL" "TODO 4"
q '.["scan-ai-gateway"].script | join(" ")' | grep -q -- '--severity HIGH,CRITICAL ' && pass "ai-gateway uses the default severity" || fail "ai-gateway's scan should use the default HIGH,CRITICAL"

# A wrong input value must be rejected by the template's options (GitLab refuses to create the pipeline).
tmp=$(mktemp -d); cp -R . "$tmp/" 2>/dev/null
sed -i.bak 's/severity: CRITICAL/severity: LOW/' "$tmp/.gitlab-ci.yml" 2>/dev/null
if grep -q 'severity: LOW' "$tmp/.gitlab-ci.yml" && (cd "$tmp" && gitlab-ci-local --preview >/dev/null 2>&1); then
  fail "severity: LOW was accepted" "TODO 1 — options: limits the allowed values"
else pass "an invalid severity is rejected before any job runs"; fi
rm -rf "$tmp"

section "Run the hello jobs (gitlab-ci-local build-hello scan-hello)"
sha=$(git rev-parse --short=8 HEAD)
glci build-hello scan-hello > .gitlab-ci-local-run.log 2>&1 && pass "build-hello and scan-hello succeeded" || fail "the hello jobs failed" "Read .gitlab-ci-local-run.log"
registry_has lab73/hello "$sha" && pass "lab73/hello:$sha pushed by the template" || fail "lab73/hello:$sha not in the registry"
finish
