. "$COURSE_ROOT/bin/lib.sh"
# (selftest) only the solution has the backend configured; the starter would create unmanaged leftovers
grep -q 'backend "kubernetes"' envs/dev/*.tf || exit 0
for e in dev prod; do $TF -chdir=envs/$e init -input=false -migrate-state -force-copy && $TF -chdir=envs/$e apply -input=false -auto-approve || exit 1; done
