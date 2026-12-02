#!/usr/bin/env bash
# What you did by hand in Grafana, via Tempo's API (TraceQL): one failed trace of the service.
. "$COURSE_ROOT/bin/lib.sh"
for _ in $(seq 1 12); do
  id=$(tempo_get '/api/search?q=%7Bresource.service.name%3D%22ai-gateway-lab101%22%20%26%26%20status%3Derror%7D&limit=5' | jq -r '.traces[0].traceID // empty')
  [ -n "$id" ] && { echo "$id"; exit 0; }; sleep 10
done
exit 1
