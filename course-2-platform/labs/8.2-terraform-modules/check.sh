#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need "$TF" jq
need_cluster
ws_chart "$PWD"
M=modules/ai-gateway

section "The module"
check "$TF fmt -check -recursive" "Run: $TF fmt -recursive" $TF fmt -check -recursive
grep -q 'validation' $M/variables.tf || fail "no validation blocks in $M/variables.tf" "TODO 1 and 2"

# probe NAME TAG REPLICAS — plan a throwaway root that calls the module; prints the plan's error output
probe_dir="$PWD/.probe"
probe() {
  rm -rf "$probe_dir"; mkdir -p "$probe_dir"
  cp envs/dev/main.tf "$probe_dir/main.tf" 2>/dev/null || return 1
  sed -i.bak -e "s#\.\./\.\./modules#$PWD/modules#; s#\${path.root}/\.\./\.\./chart#$PWD/chart#" \
      -e "s/image_tag *= *\"[^\"]*\"/image_tag = \"$1\"/; s/replicas *= *[0-9]*/replicas = $2/" "$probe_dir/main.tf"
  tf_in "$probe_dir" plan -input=false -refresh=false -no-color 2>&1
}
out=$(probe latest 1); case "$out" in *"Invalid value for variable"*image_tag*|*image_tag*"Invalid value"*|*"Invalid value for variable"*) pass "image_tag = \"latest\" is rejected at plan time";; *) fail "image_tag = \"latest\" was accepted" "TODO 1";; esac
out=$(probe 1.0.0 0); case "$out" in *"Invalid value for variable"*) pass "replicas = 0 is rejected at plan time";; *) fail "replicas = 0 was accepted" "TODO 2";; esac
out=$(probe 1.0.0 11); case "$out" in *"Invalid value for variable"*) pass "replicas = 11 is rejected";; *) fail "replicas = 11 was accepted" "TODO 2";; esac
out=$(probe 2.3.4 3); case "$out" in *"Invalid value"*|*Error*) fail "valid inputs (2.3.4, 3) were rejected: $(printf '%s' "$out" | grep -m1 Error)" "Your conditions are too strict";; *) pass "valid inputs plan cleanly";; esac
rm -rf "$probe_dir"

section "Two environments, one module"
grep -q 'modules/ai-gateway' envs/prod/main.tf 2>/dev/null && pass "envs/prod uses the module" || fail "envs/prod/main.tf does not call the module" "TODO 5"
for e in dev prod; do
  ns=lab-8-2-$e; host=lab82.localhost; n=3; tag=1.0.0
  [ $e = dev ] && { host=dev.lab82.localhost; n=1; tag=1.1.0; }
  [ -d envs/$e/.terraform ] || { fail "envs/$e not initialised/applied" "cd envs/$e && $TF init && $TF apply"; continue; }
  tf_in envs/$e plan -input=false -detailed-exitcode -no-color >/dev/null 2>&1; rc=$?
  [ $rc = 0 ] && pass "$e: applied, plan shows no changes" || fail "$e: plan wants changes (exit $rc)" "cd envs/$e && $TF apply"
  url=$(tf_in envs/$e output -raw url 2>/dev/null)
  [ "$url" = "http://$host:8088" ] && pass "$e: output url = $url" || fail "$e: output url is '${url:-missing}'" "TODO 4 (module) and the env's output"
  wait_until 90 sh -c "curl -s -H 'Host: $host' http://127.0.0.1:8088/version | grep -q '\"$tag\"'" \
    && pass "$e: $host serves $tag" || fail "$e: $host does not serve $tag" "TODO 3 — values passed to the chart"
  r=$(k -n $ns get deploy -o jsonpath='{.items[0].spec.replicas}' 2>/dev/null)
  [ "$r" = $n ] && pass "$e: $n replica(s)" || fail "$e: replicas is ${r:-none}, expected $n" "TODO 3"
done
finish
