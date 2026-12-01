. "$COURSE_ROOT/bin/lib.sh"
k -n argocd delete application lab65 --ignore-not-found --wait=true >/dev/null 2>&1
delete_ns lab-6-5
echo "Argo CD itself stays installed (namespace argocd). Remove with: helm uninstall argocd -n argocd && kubectl delete ns argocd"
