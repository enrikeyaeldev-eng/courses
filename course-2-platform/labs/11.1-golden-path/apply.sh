. "$COURSE_ROOT/bin/lib.sh"; gp_init
[ -f services/hello/deploy/main.tf ] || exit 0
glci build-hello scan-hello >/dev/null 2>&1
$TF -chdir=services/hello/deploy init -input=false >/dev/null && $TF -chdir=services/hello/deploy apply -input=false -auto-approve
