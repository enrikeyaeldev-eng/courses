. "$COURSE_ROOT/bin/lib.sh"
[ -d "$WS/.terraform" ] && (cd "$WS" && $TF destroy -input=false -auto-approve >/dev/null 2>&1)
delete_ns lab-8-1
