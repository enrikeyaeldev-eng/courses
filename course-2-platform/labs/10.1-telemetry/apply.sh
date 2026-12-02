. "$COURSE_ROOT/bin/lib.sh"
h upgrade --install lab101 "$COURSE_ROOT/platform/charts/ai-gateway" -n lab-10-1 --create-namespace -f values-lab101.yaml --wait --timeout 3m || exit 1
bash traffic.sh >/dev/null
[ "${SELFTEST:-}" = 1 ] && [ -f find-trace.sh ] && bash find-trace.sh > trace-id.txt
true
