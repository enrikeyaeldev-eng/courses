. "$COURSE_ROOT/bin/lib.sh"
for e in dev prod; do [ -d "$WS/envs/$e/.terraform" ] && $TF -chdir="$WS/envs/$e" destroy -input=false -auto-approve >/dev/null 2>&1; done
delete_ns lab-8-2-dev lab-8-2-prod
