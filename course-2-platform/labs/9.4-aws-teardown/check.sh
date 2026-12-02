#!/usr/bin/env bash
# The check IS the leftovers scan: it passes only when nothing tagged for the course (and none of the
# usual orphans) remains in the region.
. "$COURSE_ROOT/bin/lib.sh"
need aws
kubectl config get-contexts course-eks >/dev/null 2>&1 && info "kubectl context course-eks still exists (harmless; 'course aws teardown' removes it)"
exec bash "$COURSE_ROOT/platform/aws/aws.sh" leftovers
