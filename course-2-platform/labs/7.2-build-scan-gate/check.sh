#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need git gitlab-ci-local rsync docker jq helm
ci_repo_init
[ "$(http_code "http://${REGISTRY}/v2/")" = 200 ] || bail "the local registry is not running" "course cluster registry"

section "Pipeline definition"
p=$(ci_preview)
[ -n "$p" ] || bail "the pipeline does not parse" "gitlab-ci-local --preview"
q() { printf '%s' "$p" | jq -r "$1" 2>/dev/null; }
for j in build unit-tests; do
  [ "$(q ".\"$j\".cache | if type==\"array\" then .[0] else . end | .key.files | length")" -ge 1 ] 2>/dev/null \
    && [ "$(q ".\"$j\".cache | if type==\"array\" then .[0] else . end | .paths | join(\",\")")" = .nuget/packages ] \
    && pass "$j caches .nuget/packages keyed on project files" || fail "$j has no NuGet cache keyed on files" "TODO 1"
done
[ "$(q '.["build-image"].artifacts.reports.dotenv | if type=="array" then .[0] else . end')" = image.env ] \
  && pass "build-image passes image.env to later jobs (dotenv)" || fail "build-image does not publish image.env as a dotenv report" "TODO 2"
[ "$(q '.["scan-image"].cache | if type=="array" then .[0] else . end | .paths | join(",")')" = .trivy-cache ] \
  && pass "scan-image caches the Trivy DB" || fail "scan-image does not cache .trivy-cache" "TODO 3"
s=$(q '.["scan-image"].script | join(" ")')
case "$s" in *"--exit-code 1"*) case "$s" in *HIGH*CRITICAL*|*CRITICAL*HIGH*) pass "scan fails the job on HIGH/CRITICAL";; *) fail "scan does not filter on HIGH,CRITICAL" "TODO 4";; esac;; *) fail "scan never fails the job (no --exit-code 1) — that is a report, not a gate" "TODO 4";; esac
q '.["promote-image"].needs[]? | if type=="object" then .job else . end' | grep -qx scan-image && pass "promote-image needs scan-image (the gate)" || fail "promote-image does not depend on scan-image" "TODO 5"
q '.["promote-image"].rules[]?.if // empty' | grep -q 'CI_DEFAULT_BRANCH' && pass "promote-image only on the default branch" || fail "promote-image has no default-branch rule" "TODO 5"

section "Run the whole pipeline (gitlab-ci-local) — a few minutes the first time"
sha=$(git rev-parse --short=8 HEAD)
glci > .gitlab-ci-local-run.log 2>&1; rc=$?
[ $rc = 0 ] && pass "the pipeline succeeded" || fail "the pipeline failed (exit $rc)" "Read .gitlab-ci-local-run.log"
built=$(registry_digest lab72/ai-gateway "$sha")
promoted=$(registry_digest lab72/ai-gateway main)
[ -n "$built" ] && pass "pushed lab72/ai-gateway:$sha" || fail "lab72/ai-gateway:$sha is not in the registry" "TODO 2 (CI_COMMIT_SHORT_SHA is $sha here)"
[ -n "$promoted" ] && [ "$promoted" = "$built" ] && pass "lab72/ai-gateway:main is the same digest that was scanned" \
  || fail "lab72/ai-gateway:main missing or not the scanned digest (${promoted:-none})" "TODO 6"
grep -q 'IMAGE_DIGEST=sha256:' .gitlab-ci-local-run.log 2>/dev/null || [ -n "$(find .gitlab-ci-local -name image.env 2>/dev/null | xargs grep -l 'sha256:' 2>/dev/null)" ] \
  && pass "image.env holds the digest" || fail "image.env does not contain IMAGE_DIGEST=sha256:…" "TODO 2"
ls -d .gitlab-ci-local/cache/* >/dev/null 2>&1 && pass "caches were saved ($(ls .gitlab-ci-local/cache | tr '\n' ' '))" || info "no local cache directory found (gitlab-ci-local version dependent)"
finish
