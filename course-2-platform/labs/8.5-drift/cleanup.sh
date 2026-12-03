. "$COURSE_ROOT/bin/lib.sh"
[ -d "$WS/.terraform" ] && $TF -chdir="$WS" destroy -input=false -auto-approve >/dev/null 2>&1
delete_ns lab-8-5; k -n tf-state delete secret tfstate-default-lab85 --ignore-not-found >/dev/null 2>&1; true
