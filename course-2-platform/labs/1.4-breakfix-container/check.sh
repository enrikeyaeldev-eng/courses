#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"; . "$COURSE_ROOT/bin/image-checks.sh"
need docker
[ -f Dockerfile ] || bail "workspace/1.4/Dockerfile is missing"
section "The fixed image works"
build_lab_image course-lab14 Dockerfile "$COURSE_ROOT/gateway" || finish
run_and_probe course-lab14 course-lab14
docker rm -f course-lab14 >/dev/null 2>&1
user=$(docker image inspect -f '{{.Config.User}}' course-lab14 2>/dev/null)
case "$user" in ""|root|0) fail "the fix made the image run as root" "Keep USER \$APP_UID — fixing one problem must not create a security one." ;; *) pass "still non-root" ;; esac
grep -Ei '^[[:space:]]*FROM' Dockerfile | tail -1 | grep -q chiseled && pass "still chiseled" || fail "the final stage is no longer chiseled" "Keep the small runtime image."
section "Your diagnosis (diagnosis.md)"
if [ -f diagnosis.md ] && ! grep -q '<[A-Z]' diagnosis.md; then pass "diagnosis filled in"; else fail "diagnosis.md still has <PLACEHOLDERS>" "Write symptom, evidence and cause for both problems — explaining it is how you remember it."; fi
if grep -qi 'dll' diagnosis.md 2>/dev/null && grep -Eqi 'port|8080|80\b' diagnosis.md 2>/dev/null; then pass "both causes named (entry point and port)"; else fail "diagnosis does not name both causes" "One is about the entry point DLL, one about the listening port."; fi
finish
