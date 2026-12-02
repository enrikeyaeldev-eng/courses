. "$COURSE_ROOT/bin/lib.sh"
h uninstall capstone -n capstone >/dev/null 2>&1
delete_ns capstone
k -n tf-state delete secret tfstate-default-capstone --ignore-not-found >/dev/null 2>&1; true
