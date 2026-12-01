#!/usr/bin/env bash
# Checks your project on GitLab.com through the API.
#   export GITLAB_TOKEN=glpat-…        (personal access token, scope read_api — never commit it)
#   export GITLAB_PROJECT=you/ai-gateway
. "$COURSE_ROOT/bin/lib.sh"
need curl jq
[ -n "${GITLAB_TOKEN:-}" ] && [ -n "${GITLAB_PROJECT:-}" ] || bail "GITLAB_TOKEN and GITLAB_PROJECT are not set" "See the comment at the top of this checker, or the lesson."
API="${GITLAB_URL:-https://gitlab.com}/api/v4/projects/$(printf '%s' "$GITLAB_PROJECT" | sed 's|/|%2F|g')"
g() { curl -s --max-time 20 -H "PRIVATE-TOKEN: $GITLAB_TOKEN" "$API$1"; }

section "Project $GITLAB_PROJECT on GitLab.com"
proj=$(g "")
[ "$(printf '%s' "$proj" | jq -r '.id // empty')" != "" ] || bail "cannot read the project (token scope read_api? path right?)"
pass "project found (default branch: $(printf '%s' "$proj" | jq -r .default_branch))"
[ "$(printf '%s' "$proj" | jq -r .visibility)" = private ] && pass "project is private" || info "project is not private — fine for a portfolio, but never push secrets"
br=$(printf '%s' "$proj" | jq -r .default_branch)
pl=$(g "/pipelines?ref=$br&per_page=1")
st=$(printf '%s' "$pl" | jq -r '.[0].status // empty'); id=$(printf '%s' "$pl" | jq -r '.[0].id // empty')
[ "$st" = success ] && pass "latest pipeline on $br succeeded (#$id)" || fail "latest pipeline on $br: ${st:-none}" "Open CI/CD → Pipelines on GitLab.com and read the failed job's log."
if [ -n "$id" ]; then
  jobs=$(g "/pipelines/$id/jobs?per_page=50")
  for j in unit-tests build-image scan-image; do
    [ "$(printf '%s' "$jobs" | jq -r --arg j "$j" '[.[]|select(.name==$j)][0].status // "missing"')" = success ] && pass "job $j succeeded" || fail "job $j did not succeed"
  done
  [ "$(g "/pipelines/$id/test_report" | jq -r '.total_count // 0')" -gt 0 ] && pass "GitLab shows the JUnit test report" || fail "no test report on the pipeline"
fi
finish
