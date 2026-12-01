. "$COURSE_ROOT/bin/lib.sh"
command -v kapp >/dev/null && kapp delete -a lab64 -n lab-6-4 --kubeconfig-context "$KCTX" --yes >/dev/null 2>&1
delete_ns lab-6-4
