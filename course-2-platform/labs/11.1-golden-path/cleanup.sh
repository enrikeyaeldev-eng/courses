. "$COURSE_ROOT/bin/lib.sh"
[ -d "$WS/services/hello/deploy/.terraform" ] && $TF -chdir="$WS/services/hello/deploy" destroy -input=false -auto-approve >/dev/null 2>&1
delete_ns hello
