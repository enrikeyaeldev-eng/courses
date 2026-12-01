. "$COURSE_ROOT/bin/lib.sh"; need aws "$TF"
aws sts get-caller-identity >/dev/null 2>&1 || bail "AWS CLI not logged in" "aws configure sso   — see the lesson"
