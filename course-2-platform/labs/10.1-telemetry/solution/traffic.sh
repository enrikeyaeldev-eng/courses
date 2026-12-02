#!/usr/bin/env bash
# Sends 30 chat requests through the edge (some slow, a few failing) so there is something to look at.
for i in $(seq 1 30); do
  lat=$(( (i % 5) * 200 )); fail=0; [ $((i % 10)) = 0 ] && fail=100
  curl -s -o /dev/null -w "%{http_code} " -H 'Host: lab101.localhost' -H 'content-type: application/json' \
    -H "X-Mock-Latency-Ms: $lat" -H "X-Mock-Fail: $fail" \
    -d "{\"messages\":[{\"role\":\"user\",\"content\":\"request number $i about observability\"}]}" \
    http://127.0.0.1:8088/v1/chat/completions
done; echo
