. "$COURSE_ROOT/bin/lib.sh"; ws_chart
for e in dev prod; do tf_in envs/$e apply -input=false -auto-approve || exit 1; done
