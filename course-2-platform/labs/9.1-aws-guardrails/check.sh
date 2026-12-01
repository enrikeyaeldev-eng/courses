#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need aws jq
id=$(aws sts get-caller-identity --output json 2>/dev/null) || bail "AWS CLI not logged in" "aws configure sso"
arn=$(printf '%s' "$id" | jq -r .Arn); acct=$(printf '%s' "$id" | jq -r .Account)
section "Who you are"
case "$arn" in *:root) fail "you are using the ROOT user" "Create an IAM Identity Center user (or IAM user) with MFA and use that — lesson step 1";; *) pass "not the root user ($arn)";; esac
section "Budget"
b=$(aws budgets describe-budget --account-id "$acct" --budget-name course-budget --output json 2>/dev/null)
[ -n "$b" ] || bail "budget 'course-budget' not found" "terraform apply in workspace/9.1"
lim=$(printf '%s' "$b" | jq -r '.Budget.BudgetLimit.Amount|tonumber')
awk -v l="$lim" 'BEGIN{exit !(l<=10)}' && pass "monthly limit US\$$lim (≤ 10)" || fail "limit is US\$$lim" "keep it at 10 or less while learning"
nots=$(aws budgets describe-notifications-for-budget --account-id "$acct" --budget-name course-budget --output json 2>/dev/null)
printf '%s' "$nots" | jq -e '.Notifications[]|select(.NotificationType=="ACTUAL" and .Threshold<=50)' >/dev/null && pass "alert at ≤50 % actual spend" || fail "no ACTUAL alert at 50 %" "TODO 1"
printf '%s' "$nots" | jq -e '.Notifications[]|select(.NotificationType=="FORECASTED")' >/dev/null && pass "forecast alert" || fail "no FORECASTED alert" "TODO 2"
finish
