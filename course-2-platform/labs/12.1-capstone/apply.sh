. "$COURSE_ROOT/bin/lib.sh"; capstone_init
glci --manual deploy > .gitlab-ci-local-run.log 2>&1 || { tail -40 .gitlab-ci-local-run.log; exit 1; }
