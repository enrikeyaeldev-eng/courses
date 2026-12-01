#!/usr/bin/env bash
# ~2 minutes of mixed traffic: fast, slow and some failing requests.
for i in $(seq 1 120); do
  lat=$(( (i % 6) * 150 )); fail=0; [ $((i % 8)) = 0 ] && fail=100
  curl -s -o /dev/null -H 'Host: lab102.localhost' -H 'content-type: application/json' -H "X-Mock-Latency-Ms: $lat" -H "X-Mock-Fail: $fail" \
    -d "{\"messages\":[{\"role\":\"user\",\"content\":\"tell me about request $i and golden signals please\"}]}" http://127.0.0.1:8088/v1/chat/completions
  sleep 0.5
done
