#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"; . "$COURSE_ROOT/bin/image-checks.sh"
need docker
section "Build"
[ -f Dockerfile ] || bail "workspace/1.1/Dockerfile is missing"
grep -Eq '^[[:space:]]*FROM[[:space:]]' Dockerfile || bail "Dockerfile has no FROM instruction yet" "Start with TODO 1."
build_lab_image course-lab11 Dockerfile "$COURSE_ROOT/gateway" || finish
section "Run"
run_and_probe course-lab11 course-lab11
docker rm -f course-lab11 >/dev/null 2>&1
finish
