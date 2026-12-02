#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need "$TF" jq
need_cluster

section "Git hygiene"
grep -Eq '^\.terraform/?$|^\*\*/\.terraform/?$' .gitignore && grep -Eq '^\*\.tfstate' .gitignore \
  && pass ".gitignore excludes .terraform/ and *.tfstate*" || fail ".gitignore does not exclude .terraform/ and *.tfstate" "TODO in .gitignore — state can contain secrets"

for e in dev prod; do
  section "$e"
  grep -q 'backend "kubernetes"' envs/$e/main.tf && pass "backend \"kubernetes\" configured" || { fail "no kubernetes backend in envs/$e/main.tf" "TODO in envs/$e/main.tf, then $TF init -migrate-state"; continue; }
  sec=tfstate-default-lab83-$e
  k -n tf-state get secret $sec >/dev/null 2>&1 && pass "state lives in Secret tf-state/$sec" || { fail "Secret tf-state/$sec not found" "cd envs/$e && $TF init -migrate-state"; continue; }
  n=$(k -n tf-state get secret $sec -o jsonpath='{.data.tfstate}' | base64 -d 2>/dev/null | gzip -dc 2>/dev/null | jq '.resources|length' 2>/dev/null)
  [ "${n:-0}" -ge 2 ] && pass "remote state holds $n resources" || fail "remote state is empty" "Apply (or migrate) so the resources are in the remote state"
  if [ -s envs/$e/terraform.tfstate ] && [ "$(jq '.resources|length' envs/$e/terraform.tfstate 2>/dev/null)" != 0 ]; then
    fail "a local terraform.tfstate with resources still exists" "After -migrate-state you can delete envs/$e/terraform.tfstate*"
  else pass "no live local state file"; fi
  tf_in envs/$e plan -input=false -detailed-exitcode -no-color >/dev/null 2>&1; rc=$?
  [ $rc = 0 ] && pass "plan: no changes" || fail "plan wants changes (exit $rc)" "cd envs/$e && $TF apply"
  [ "$(k get ns lab-8-3-$e -o jsonpath='{.metadata.labels.course\.platform/env}' 2>/dev/null)" = $e ] && pass "namespace lab-8-3-$e exists" || fail "namespace lab-8-3-$e missing"
done
[ -n "$(k -n tf-state get secret tfstate-default-lab83-dev -o name 2>/dev/null)" ] && [ -n "$(k -n tf-state get secret tfstate-default-lab83-prod -o name 2>/dev/null)" ] \
  && pass "dev and prod have separate states (a mistake in one cannot destroy the other)"
finish
