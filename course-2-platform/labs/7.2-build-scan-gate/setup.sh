. "$COURSE_ROOT/bin/lib.sh"
need git gitlab-ci-local rsync docker
bash "$COURSE_ROOT/platform/kind/cluster.sh" registry >/dev/null
ci_repo_init
