#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need git gitlab-ci-local rsync docker jq helm
ci_repo_init
[ -f .gitlab-ci.yml ] || bail "no .gitlab-ci.yml in workspace/7.1" "course start 7.1"

section "Pipeline definition (gitlab-ci-local --preview)"
p=$(ci_preview)
[ -n "$p" ] || bail "the pipeline does not parse" "Run: gitlab-ci-local --preview   (GitLab's schema check prints the line)"
q() { printf '%s' "$p" | jq -r "$1" 2>/dev/null; }
pass "the pipeline parses and passes GitLab's schema"

rules=$(q '[.workflow.rules[]?.if // empty] | join(" | ")')
case "$rules" in *merge_request_event*) mr=1;; *) mr=0;; esac
case "$rules" in *CI_DEFAULT_BRANCH*) db=1;; *) db=0;; esac
case "$rules" in *CI_COMMIT_TAG*) tg=1;; *) tg=0;; esac
[ "$mr$db$tg" = 111 ] && pass "workflow:rules → merge requests, default branch, tags" || fail "workflow:rules incomplete (got: ${rules:-none})" "TODO 1"
[ "$(q '[.stages[] | select(. == "build" or . == "test")] | join(",")')" = "build,test" ] && pass "stages: build → test" || fail "stages should be build, then test" "TODO 2"
[ "$(q '.build.stage')" = build ] && case "$(q '.build.image.name // .build.image')" in mcr.microsoft.com/dotnet/sdk:10.0*) true;; *) false;; esac \
  && pass "build runs in stage build on the .NET 10 SDK image" || fail "build: stage or image wrong" "TODO 3"
[ "$(q '.["unit-tests"].artifacts.reports.junit | if type=="array" then .[0] else . end')" = TestResults/junit.xml ] \
  && pass "unit-tests publishes a JUnit report" || fail "unit-tests has no artifacts:reports:junit TestResults/junit.xml" "TODO 4"
[ "$(q '.["unit-tests"].artifacts.when')" = always ] && pass "…even when tests fail (when: always)" || fail "the report is lost when tests fail" "TODO 4 — artifacts:when: always"
[ "$(q '.["lint-dockerfile"].needs | if type=="array" then length else "unset" end')" = 0 ] \
  && pass "lint-dockerfile has needs: [] (starts at once, DAG)" || fail "lint-dockerfile waits for the build stage" "TODO 5 — needs: []"
grep -Eq '^[[:space:]]*(only|except):' .gitlab-ci.yml && fail "only/except are deprecated" "Use rules: instead." || pass "no deprecated only/except"

section "Run it locally (gitlab-ci-local) — first run pulls the .NET SDK image, ~2–4 min"
glci > .gitlab-ci-local-run.log 2>&1; rc=$?
[ $rc = 0 ] && pass "the pipeline succeeded" || fail "the pipeline failed (exit $rc)" "Read .gitlab-ci-local-run.log — the failing job's output is there."
j=$(find .gitlab-ci-local/artifacts -path '*unit-tests*' -name junit.xml 2>/dev/null | head -1)
if [ -n "$j" ] && grep -q '<testsuite' "$j"; then
  pass "JUnit report collected: $(grep -o 'tests="[0-9]*"' "$j" | head -1)"
else fail "no junit.xml collected from unit-tests" "artifacts: paths: [TestResults/] — gitlab-ci-local (like a download from GitLab) only keeps files listed in paths"; fi
finish
