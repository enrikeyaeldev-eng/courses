. "$COURSE_ROOT/bin/lib.sh"
for e in dev prod; do [ -d "$WS/envs/$e/.terraform" ] && $TF -chdir="$WS/envs/$e" destroy -input=false -auto-approve >/dev/null 2>&1; done
delete_ns lab-8-3-dev lab-8-3-prod
k -n tf-state delete secret tfstate-default-lab83-dev tfstate-default-lab83-prod --ignore-not-found >/dev/null 2>&1; true
