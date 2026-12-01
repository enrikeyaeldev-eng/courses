#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"

section "Tools"
for c in docker kind kubectl helm jq curl git; do
  check "$c is installed" "Install it (README → Install), then run 'course doctor'." command -v "$c"
done
check "Docker daemon is running" "Start Docker Desktop (or: sudo systemctl start docker)." docker info

section "Study plan (workspace/0.1/plan.md)"
if [ ! -f plan.md ]; then bail "plan.md is missing" "course reset 0.1 && course start 0.1"; fi
if grep -q '<[A-Z]' plan.md; then
  fail "plan.md still has <PLACEHOLDERS>" "Replace every <...> with your own words: $(grep -o '<[A-Z][^>]*>' plan.md | head -1)"
else
  pass "all placeholders filled in"
fi
n=$(grep -Eic '^- *(if|si) .+, *(then|entonces) ' plan.md)
if [ "$n" -ge 4 ]; then pass "$n if–then rules written"; else fail "only $n if–then rules (need 4: two sessions, warm-up, obstacle)" "Write each as: - If <situation>, then I will <action>."; fi
finish
