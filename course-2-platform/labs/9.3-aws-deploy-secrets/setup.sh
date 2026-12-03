. "$COURSE_ROOT/bin/lib.sh"; need aws "$TF" kubectl docker helm
kubectl --context course-eks get nodes >/dev/null 2>&1 || bail "the EKS cluster from lab 9.2 is not reachable" "Do lab 9.2 first (and remember: it is billing by the hour)."
ws_chart
