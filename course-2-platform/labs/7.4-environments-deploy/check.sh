#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need git gitlab-ci-local rsync docker jq helm
need_cluster
ci_repo_init
ci_lab74_files

section "Pipeline definition"
p=$(ci_preview)
[ -n "$p" ] || bail "the pipeline does not parse" "gitlab-ci-local --preview"
q() { printf '%s' "$p" | jq -r "$1" 2>/dev/null; }
env_of() { q ".\"$1\".environment | if type==\"string\" then . else (.name + \" \" + (.url // \"\")) end"; }
[ "$(env_of deploy-staging)" = "staging http://staging.lab74.localhost:8088" ] && pass "deploy-staging → environment staging with URL" || fail "deploy-staging environment is '$(env_of deploy-staging)'" "TODO 1"
q '.["deploy-staging"].rules[]?.if // empty' | grep -q CI_DEFAULT_BRANCH && pass "staging deploys only from the default branch" || fail "deploy-staging has no default-branch rule" "TODO 2"
[ "$(q 'has("deploy-production")')" = true ] || bail "no deploy-production job" "TODO 3"
[ "$(env_of deploy-production)" = "production http://lab74.localhost:8088" ] && pass "deploy-production → environment production with URL" || fail "deploy-production environment is '$(env_of deploy-production)'" "TODO 3"
q '.["deploy-production"].needs[]? | if type=="object" then .job else . end' | grep -qx deploy-staging && pass "production needs staging" || fail "deploy-production does not need deploy-staging" "TODO 3"
[ "$(q '[.["deploy-production"].rules[]? | select((.if // "" | test("CI_DEFAULT_BRANCH")) and .when=="manual")] | length')" -ge 1 ] \
  && pass "production is manual, default branch only" || fail "deploy-production should be a default-branch rule with when: manual" "TODO 3 — put when: manual inside the rule"
[ "$(q '.["deploy-production"].allow_failure // "unset"')" != true ] || info "allow_failure: true on a manual job lets the pipeline pass without deploying — fine, but know it"
[ "$(q '.["deploy-production"].resource_group // ""')" = production ] && pass "resource_group: production (one deploy at a time)" || fail "no resource_group on deploy-production" "TODO 4"

section "Run it: automatic part (gitlab-ci-local)"
glci > .gitlab-ci-local-run.log 2>&1 && pass "pipeline succeeded" || fail "pipeline failed" "Read .gitlab-ci-local-run.log"
[ "$(h status ai-gateway -n lab-7-4-staging -o json 2>/dev/null | jq -r '.info.status // empty')" = deployed ] && pass "staging release deployed" || fail "no staging release"
h status ai-gateway -n lab-7-4-production >/dev/null 2>&1 && fail "production was deployed WITHOUT the manual step" "TODO 3 — when: manual" || pass "production waits for a human"

section "Run it: press play (gitlab-ci-local --manual deploy-production)"
glci --manual deploy-production > .gitlab-ci-local-run-prod.log 2>&1 && pass "pipeline with the manual job succeeded" || fail "pipeline with production failed" "Read .gitlab-ci-local-run-prod.log"
for pair in "staging.lab74.localhost" "lab74.localhost"; do
  wait_until 60 sh -c "[ \"\$(curl -s -o /dev/null -w %{http_code} -H 'Host: $pair' http://127.0.0.1:8088/readyz)\" = 200 ]" \
    && pass "http://$pair:8088 is up" || fail "http://$pair:8088 does not answer"
done
finish
