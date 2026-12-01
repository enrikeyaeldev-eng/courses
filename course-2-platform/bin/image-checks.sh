# shellcheck shell=bash
# Shared assertions for container labs (sourced by checkers after lib.sh).

# build_lab_image TAG DOCKERFILE CONTEXT — builds; on failure shows the last lines of the build log
build_lab_image() {
  local log; log="$(mktemp)"
  if docker build -f "$2" -t "$1" "$3" >"$log" 2>&1; then
    pass "image builds from $(basename "$2")"; rm -f "$log"; return 0
  fi
  fail "docker build failed" "Last lines of the build output:"
  tail -8 "$log" | sed 's/^/      /'; rm -f "$log"; return 1
}

# run_and_probe TAG NAME [docker run args...] — runs the container on a free port, sets RUN_PORT
run_and_probe() {
  local tag="$1" name="$2"; shift 2
  docker rm -f "$name" >/dev/null 2>&1
  RUN_PORT="$(free_port)"
  if ! docker run -d --name "$name" -p "127.0.0.1:${RUN_PORT}:8080" "$@" "$tag" >/dev/null 2>&1; then
    fail "container failed to start" "Try: docker run --rm -p 8080:8080 $tag"; return 1
  fi
  if wait_until 40 sh -c "[ \"\$(curl -s -o /dev/null -w '%{http_code}' http://127.0.0.1:${RUN_PORT}/healthz)\" = 200 ]"; then
    pass "container answers GET /healthz on port 8080"
  else
    local state code
    state=$(docker inspect -f '{{.State.Status}}' "$name" 2>/dev/null)
    code=$(docker inspect -f '{{.State.ExitCode}}' "$name" 2>/dev/null)
    fail "no answer on port 8080 (container is '$state', exit code $code)" "Read the logs: docker logs $name"
    docker logs --tail 5 "$name" 2>&1 | sed 's/^/      /'
    return 1
  fi
  local c; c=$(gw_chat "http://127.0.0.1:${RUN_PORT}")
  if [ "$c" = 200 ]; then pass "POST /v1/chat/completions answers (mock model)"; else fail "chat endpoint returned $c" "docker logs $name"; fi
}
