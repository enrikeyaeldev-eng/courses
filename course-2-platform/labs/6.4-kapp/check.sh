#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need kapp jq
need_cluster
NS=lab-6-4
KA() { kapp "$@" -a lab64 -n $NS --kubeconfig-context "$KCTX" --json --tty=false 2>/dev/null; }

section "kapp application lab64"
inv=$(KA inspect)
[ -n "$inv" ] && printf '%s' "$inv" | jq -e '.Tables[0].Rows|length>0' >/dev/null 2>&1 \
  || bail "kapp app lab64 not found in namespace $NS" "Step 1 — kapp deploy -a lab64 -n $NS -f app/ -f old/ --kubeconfig-context $KCTX"
kinds=$(printf '%s' "$inv" | jq -r '[.Tables[0].Rows[] | .kind + "/" + .name] | join(" ")')
info "owns: $kinds"
case " $kinds " in *" Deployment/ai-gateway "*) pass "the app owns Deployment/ai-gateway";; *) fail "Deployment/ai-gateway is not part of the app";; esac
case " $kinds " in *" ConfigMap/legacy-config "*) fail "legacy-config is still part of the app" "Step 2 — deploy app/ only";; *) pass "legacy-config is no longer part of the app";; esac
k -n $NS get configmap legacy-config >/dev/null 2>&1 && fail "ConfigMap legacy-config still exists in the cluster" "Step 2 — kapp deletes what you remove from the files" || pass "kapp deleted legacy-config from the cluster"
n=$(KA app-change list | jq '.Tables[0].Rows|length' 2>/dev/null)
[ "${n:-0}" -ge 2 ] && pass "$n recorded app changes (v1 deploy, v2 deploy)" || fail "only ${n:-0} app change(s) recorded" "Run step 1 and step 2."
wait_until 60 deployment_available $NS ai-gateway 2 && pass "ai-gateway has 2 ready replicas" || fail "ai-gateway not ready"
file_has steps.sh '^[^#]*--diff-changes' && pass "step 2 shows the diff before applying" || fail "steps.sh does not use --diff-changes" "Step 2"
file_has steps.sh '^[^#]*kapp[^#]*inspect' && pass "step 3 inspects the app" || fail "steps.sh does not run kapp inspect" "Step 3"
finish
