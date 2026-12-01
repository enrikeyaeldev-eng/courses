. "$COURSE_ROOT/bin/lib.sh"; h uninstall lab53 -n lab-5-3 >/dev/null 2>&1; delete_ns lab-5-3
echo "Keeping namespace 'ollama' and its model volume (re-downloading is slow). Remove with: kubectl delete ns ollama"
