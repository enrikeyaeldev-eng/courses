. "$COURSE_ROOT/bin/lib.sh"; delete_ns lab-11-2
k delete validatingadmissionpolicy course-image-policy --ignore-not-found >/dev/null 2>&1
k delete validatingadmissionpolicybinding course-image-policy --ignore-not-found >/dev/null 2>&1; true
