. "$COURSE_ROOT/bin/lib.sh"; h uninstall lab53 -n lab-5-3 >/dev/null 2>&1; delete_ns lab-5-3
# The StatefulSet's volumeClaimTemplates are immutable, so remove it (and the pull Job) for a clean retry.
# Its PVC is kept on purpose: the downloaded model survives a reset.
k -n ollama delete sts/ollama job/pull-model --ignore-not-found >/dev/null 2>&1
echo "Keeping namespace 'ollama' and its model volume (re-downloading is slow). Remove with: kubectl delete ns ollama"
