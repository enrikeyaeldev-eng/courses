# shellcheck shell=bash
# Shared helpers for lab checkers and setup scripts.
# Portable to macOS's bash 3.2: no associative arrays, no GNU-only flags, no `timeout`.

COURSE_ROOT="${COURSE_ROOT:-$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)}"
export COURSE_ROOT
CLUSTER_NAME="${COURSE_CLUSTER_NAME:-course}"
KCTX="kind-${CLUSTER_NAME}"
REGISTRY_NAME="${COURSE_REGISTRY_NAME:-course-registry}"
REGISTRY_PORT="${COURSE_REGISTRY_PORT:-5001}"
REGISTRY="localhost:${REGISTRY_PORT}"
TF="${TF:-terraform}"   # set TF=tofu to use OpenTofu everywhere
export KCTX REGISTRY TF

if [ -t 1 ] && [ -z "${NO_COLOR:-}" ]; then
  C_RED=$'\033[31m'; C_GRN=$'\033[32m'; C_YEL=$'\033[33m'; C_DIM=$'\033[2m'; C_B=$'\033[1m'; C_0=$'\033[0m'
else
  C_RED=""; C_GRN=""; C_YEL=""; C_DIM=""; C_B=""; C_0=""
fi

_FAILS=0
_PASSES=0

# pass "what was verified"
pass() { _PASSES=$((_PASSES + 1)); printf '  %s✔%s %s\n' "$C_GRN" "$C_0" "$1"; }

# fail "what is wrong" ["how to investigate / fix"]
fail() {
  _FAILS=$((_FAILS + 1))
  printf '  %s✘ %s%s\n' "$C_RED" "$1" "$C_0"
  if [ -n "${2:-}" ]; then printf '    %s→ %s%s\n' "$C_YEL" "$2" "$C_0"; fi
}

info() { printf '  %s%s%s\n' "$C_DIM" "$1" "$C_0"; }
section() { printf '\n%s%s%s\n' "$C_B" "$1" "$C_0"; }

# check "description" "hint if it fails" command [args...]  — runs a command, pass/fail on its exit code
check() {
  local desc="$1" hint="$2"; shift 2
  if "$@" >/dev/null 2>&1; then pass "$desc"; else fail "$desc" "$hint"; fi
}

# finish — print a summary and exit non-zero if anything failed
finish() {
  echo
  if [ "$_FAILS" -eq 0 ]; then
    printf '%sPASS%s — %d checks passed.\n' "$C_GRN$C_B" "$C_0" "$_PASSES"
    exit 0
  fi
  printf '%sNOT YET%s — %d of %d checks failed. Fix the first ✘ first; later ones often follow from it.\n' \
    "$C_RED$C_B" "$C_0" "$_FAILS" "$((_FAILS + _PASSES))"
  printf 'Stuck? %scourse hint %s%s shows the next hint.\n' "$C_B" "${LAB_ID:-<lab>}" "$C_0"
  exit 1
}

# bail "message" — a precondition is missing; stop immediately (counts as a failure)
bail() { fail "$1" "${2:-}"; finish; }

need() {
  local c
  for c in "$@"; do
    command -v "$c" >/dev/null 2>&1 || bail "'$c' is not installed" "Run 'course doctor' for install instructions."
  done
}

# k ... — kubectl against the course cluster only (never your work clusters)
k() { kubectl --context "$KCTX" "$@"; }
h() { helm --kube-context "$KCTX" "$@"; }

cluster_running() { k get --raw /readyz >/dev/null 2>&1; }
need_cluster() {
  need kubectl kind
  cluster_running || bail "The course cluster is not running" "Run: course cluster up"
}

# wait_until SECONDS cmd [args...] — retry a command once a second until it succeeds
wait_until() {
  local deadline=$(( $(date +%s) + $1 )); shift
  while :; do
    if "$@" >/dev/null 2>&1; then return 0; fi
    [ "$(date +%s)" -ge "$deadline" ] && return 1
    sleep 1
  done
}

# http_code URL [curl args...] — prints the HTTP status code (000 on connection failure)
http_code() { local u="$1"; shift; curl -s -o /dev/null -w '%{http_code}' --max-time "${HTTP_TIMEOUT:-10}" "$@" "$u" 2>/dev/null || true; }

# http_body URL [curl args...]
http_body() { local u="$1"; shift; curl -s --max-time "${HTTP_TIMEOUT:-10}" "$@" "$u" 2>/dev/null || true; }

chat_json() { printf '{"messages":[{"role":"user","content":"%s"}]}' "$1"; }

# free_port — an unused local TCP port (for temporary port-forwards)
free_port() {
  local p
  for p in 18081 18082 18083 18084 18085 18086 18087 18089 18090 18091 18092; do
    if ! (exec 3<>/dev/tcp/127.0.0.1/$p) 2>/dev/null; then echo "$p"; return; fi
    exec 3>&- 2>/dev/null || true
  done
  echo 18099
}

# port_forward NAMESPACE TARGET REMOTE_PORT — starts kubectl port-forward in the background,
# sets PF_PORT and PF_PID, and waits until it accepts connections.
port_forward() {
  PF_PORT="$(free_port)"
  k -n "$1" port-forward "$2" "${PF_PORT}:$3" >/dev/null 2>&1 &
  PF_PID=$!
  wait_until 20 curl -s -o /dev/null "http://127.0.0.1:${PF_PORT}/" || true
}
stop_port_forward() { if [ -n "${PF_PID:-}" ]; then kill "$PF_PID" 2>/dev/null; wait "$PF_PID" 2>/dev/null; fi; PF_PID=""; return 0; }
trap 'stop_port_forward 2>/dev/null' EXIT

# registry_has REPO TAG
registry_has() { [ "$(http_code "http://${REGISTRY}/v2/$1/manifests/$2" -H 'Accept: application/vnd.oci.image.index.v1+json, application/vnd.oci.image.manifest.v1+json, application/vnd.docker.distribution.manifest.v2+json, application/vnd.docker.distribution.manifest.list.v2+json')" = "200" ]; }
registry_digest() {
  curl -sI --max-time 10 -H 'Accept: application/vnd.oci.image.index.v1+json, application/vnd.oci.image.manifest.v1+json, application/vnd.docker.distribution.manifest.v2+json, application/vnd.docker.distribution.manifest.list.v2+json' \
    "http://${REGISTRY}/v2/$1/manifests/$2" | tr -d '\r' | awk -F': ' 'tolower($1)=="docker-content-digest"{print $2}'
}

# ensure_gateway_image TAG — make sure localhost:5001/ai-gateway:TAG exists (built from the ready-made gateway)
ensure_gateway_image() {
  local tag="${1:-1.0.0}"
  registry_has ai-gateway "$tag" && return 0
  info "Building the reference gateway image ${REGISTRY}/ai-gateway:${tag} (first time only, ~1–2 min)…"
  docker build -q --build-arg APP_VERSION="$tag" -t "${REGISTRY}/ai-gateway:${tag}" "$COURSE_ROOT/gateway" >/dev/null \
    && docker push -q "${REGISTRY}/ai-gateway:${tag}" >/dev/null
}

# file_has FILE REGEX — grep -E on a file
file_has() { [ -f "$1" ] && grep -Eq -- "$2" "$1"; }

# yaml_to_json FILE — uses kubectl's YAML parser so no extra tool (yq) is needed for Kubernetes YAML
manifest_json() { k create --dry-run=client -o json -f "$1" 2>/dev/null; }

# ---------- higher-level helpers used by many labs ----------

# ensure_ns NAME — create a namespace if missing
ensure_ns() { k get ns "$1" >/dev/null 2>&1 || k create ns "$1" >/dev/null; }

# ensure_edge_gateway — the shared Gateway API entry point (you build it yourself in lab 4.4)
ensure_edge_gateway() {
  bash "$COURSE_ROOT/platform/kind/cluster.sh" addons gateway >/dev/null
  k apply -f "$COURSE_ROOT/platform/kind/edge-gateway.yaml" >/dev/null
  wait_until 60 sh -c "kubectl --context $KCTX -n gateway-system get gateway edge -o jsonpath='{.status.conditions[?(@.type==\"Programmed\")].status}' | grep -q True"
}

# gw_chat BASE_URL [extra curl args] — POST a chat request; works with this course's gateway
# (/v1/chat/completions) and the Course 1 gateway (/v1/chat). Prints the HTTP status.
gw_chat() {
  local base="$1"; shift
  local code
  code=$(http_code "$base/v1/chat/completions" -X POST -H 'content-type: application/json' -d "$(chat_json "course check")" "$@")
  if [ "$code" = 404 ]; then
    code=$(http_code "$base/v1/chat" -X POST -H 'content-type: application/json' -d "$(chat_json "course check")" "$@")
  fi
  echo "$code"
}

# gw_ready BASE_URL — HTTP status of /readyz (or Course 1's /health/ready)
gw_ready() {
  local c; c=$(http_code "$1/readyz")
  [ "$c" = 404 ] && c=$(http_code "$1/health/ready")
  echo "$c"
}

# deployment_available NS NAME [MIN_READY]
deployment_available() {
  local ready; ready=$(k -n "$1" get deploy "$2" -o jsonpath='{.status.readyReplicas}' 2>/dev/null)
  [ "${ready:-0}" -ge "${3:-1}" ]
}

# glci [args] — gitlab-ci-local with the course's local settings:
#   * the host Docker socket (jobs can build images, like a docker:dind service on GitLab.com)
#   * the "kind" Docker network (deploy jobs can reach the cluster API)
glci() {
  # shellcheck disable=SC2086
  local net=""; docker network inspect kind >/dev/null 2>&1 && net="--network kind"
  gitlab-ci-local --volume /var/run/docker.sock:/var/run/docker.sock $net ${COURSE_GLCI_EXTRA:-} "$@"
}

# kubeconfig_internal — kubeconfig that works from containers on the "kind" network
kubeconfig_internal() { kind get kubeconfig --name "$CLUSTER_NAME" --internal; }

# drun — helper containers (hadolint, trivy, promtool); COURSE_DOCKER_EXTRA lets unusual environments add flags
# shellcheck disable=SC2086
drun() { docker run --rm ${COURSE_DOCKER_EXTRA:-} "$@"; }

export TF_PLUGIN_CACHE_DIR="${TF_PLUGIN_CACHE_DIR:-$COURSE_ROOT/.course/tf-plugin-cache}"
mkdir -p "$TF_PLUGIN_CACHE_DIR" 2>/dev/null || true

# delete_ns NAME... — delete namespaces and wait until they are really gone
delete_ns() { local n; for n in "$@"; do k delete ns "$n" --ignore-not-found --wait=true --timeout=120s >/dev/null 2>&1; done; true; }

# yaml2json FILE|- — any YAML document → JSON (uses helm, which the course needs anyway; no yq/python)
yaml2json() {
  local f="$1" tmp=""
  if [ "$f" = - ]; then tmp="$(mktemp)"; cat > "$tmp"; f="$tmp"; fi
  helm template y "$COURSE_ROOT/bin/yaml2json-chart" --set-file src="$f" 2>/dev/null | sed '/^---/d;/^# Source/d'
  [ -n "$tmp" ] && rm -f "$tmp"; return 0
}

# ci_repo_init — turn the current lab workspace into a Git repo holding a copy of the gateway,
# because gitlab-ci-local (like GitLab) runs pipelines for a Git repository. Idempotent.
ci_repo_init() {
  local ws="${1:-$WS}"
  [ -d "$ws/gateway/src" ] || { mkdir -p "$ws/gateway"; (cd "$COURSE_ROOT/gateway" && tar --exclude=bin --exclude=obj --exclude=TestResults -cf - .) | (cd "$ws/gateway" && tar -xf -); }
  if [ ! -d "$ws/.git" ]; then
    ( cd "$ws" && git init -q -b main && git remote add origin https://gitlab.example.com/learner/ai-gateway.git \
      && printf '.gitlab-ci-local/\n.gitlab-ci-local-*\nbin/\nobj/\nTestResults/\n*.kubeconfig\n' > .gitignore \
      && git add -A && git -c user.name=learner -c user.email=learner@example.com commit -qm "initial import" )
  fi
}

# ci_preview — the fully resolved pipeline (includes and inputs expanded) as JSON
ci_preview() { gitlab-ci-local --preview 2>/dev/null | yaml2json -; }

# ci_kube_vars — write .gitlab-ci-local-variables.yml with a file-type variable KUBE_CONFIG holding a kubeconfig
# that works from job containers on the "kind" network. Like a masked CI/CD "File" variable on GitLab.com.
# Never commit this file (.gitignore excludes it).
ci_kube_vars() {
  local ws="${1:-$WS}"
  { echo "KUBE_CONFIG:"; echo "  type: file"; echo "  values:"; echo "    '*': |"; kubeconfig_internal | sed 's/^/      /'; } > "$ws/.gitlab-ci-local-variables.yml"
}
# ci_lab74_files — the chart the pipeline deploys, plus the kubeconfig variable
ci_lab74_files() {
  local ws="${1:-$WS}"
  [ -d "$ws/chart/ai-gateway" ] || { mkdir -p "$ws/chart"; cp -R "$COURSE_ROOT/platform/charts/ai-gateway" "$ws/chart/"; }
  # The chart must be committed: gitlab-ci-local copies the Git checkout into the job, not stray files
  # (same fix as capstone_init; without it every deploy job fails with "repo chart not found").
  if [ -n "$(cd "$ws" && git status --porcelain chart 2>/dev/null)" ]; then
    (cd "$ws" && git add chart && git -c user.name=learner -c user.email=learner@example.com commit -qm "add the platform chart")
  fi
  ci_kube_vars "$ws"
}

# ws_chart [DIR] — copy the reference chart into the workspace (labs whose code deploys it by path)
ws_chart() { local ws="${1:-$WS}"; [ -d "$ws/chart/ai-gateway" ] || { mkdir -p "$ws/chart"; cp -R "$COURSE_ROOT/platform/charts/ai-gateway" "$ws/chart/"; }; }

# tf_in DIR args… — run terraform/tofu in DIR (init on first use)
tf_in() { local d="$1"; shift; [ -d "$d/.terraform" ] || $TF -chdir="$d" init -input=false >/dev/null 2>&1; $TF -chdir="$d" "$@"; }

# ensure_lgtm — the in-cluster observability stack (Module 10)
ensure_lgtm() { bash "$COURSE_ROOT/platform/kind/cluster.sh" addons observability >/dev/null; }

# prom_query PROMQL — instant query against the in-cluster Prometheus; prints the JSON result array
prom_query() {
  local pf=$(( 19090 + RANDOM % 500 )) pid r
  k -n observability port-forward svc/lgtm "$pf:9090" >/dev/null 2>&1 & pid=$!
  wait_until 15 curl -s -o /dev/null "http://127.0.0.1:$pf/-/ready"
  r=$(curl -s --max-time 15 --data-urlencode "query=$1" "http://127.0.0.1:$pf/api/v1/query" | jq -c '.data.result // []' 2>/dev/null)
  kill $pid 2>/dev/null; wait $pid 2>/dev/null
  printf '%s' "${r:-[]}"
}

# tempo_get PATH — GET against the in-cluster Tempo API (port 3200); prints the body
tempo_get() {
  local pf=$(( 13200 + RANDOM % 500 )) pid r
  k -n observability port-forward svc/lgtm "$pf:3200" >/dev/null 2>&1 & pid=$!
  wait_until 15 curl -s -o /dev/null "http://127.0.0.1:$pf/ready"
  r=$(curl -s --max-time 15 "http://127.0.0.1:$pf$1")
  kill $pid 2>/dev/null; wait $pid 2>/dev/null
  printf '%s' "$r"
}

# gp_init — lab 11.1 workspace: a Git repo with the platform's golden path in it (CI includes need it in-repo)
gp_init() {
  local ws="${1:-$WS}"
  mkdir -p "$ws/platform"; [ -d "$ws/platform/golden-path" ] || cp -R "$COURSE_ROOT/platform/golden-path" "$ws/platform/"
  if [ ! -d "$ws/.git" ]; then
    ( cd "$ws" && git init -q -b main && git remote add origin https://gitlab.example.com/learner/platform-services.git \
      && printf '.gitlab-ci-local/\n.gitlab-ci-local-*\n.terraform/\n*.tfstate*\n' > .gitignore \
      && git add -A && git -c user.name=learner -c user.email=learner@example.com commit -qm "initial import" )
  fi
}

# capstone_init — repo with the gateway (or YOUR gateway: see CAPSTONE.md), the chart, and local CI variables:
#   KUBE_CONFIG (file) and GATEWAY_API_KEY (generated once; on GitLab.com: a masked, protected variable)
capstone_init() {
  local ws="${1:-$WS}"
  ws_chart "$ws"; ci_repo_init "$ws"; ci_kube_vars "$ws"
  # The chart must be committed: gitlab-ci-local copies the Git checkout into the job, not stray files.
  if [ -n "$(cd "$ws" && git status --porcelain chart 2>/dev/null)" ]; then
    (cd "$ws" && git add chart && git -c user.name=learner -c user.email=learner@example.com commit -qm "add the platform chart")
  fi
  local key_file="$COURSE_ROOT/.course/capstone-api-key"
  [ -s "$key_file" ] || { mkdir -p "$COURSE_ROOT/.course"; LC_ALL=C tr -dc 'a-f0-9' < /dev/urandom | head -c 32 > "$key_file"; }
  printf 'GATEWAY_API_KEY: "%s"\n' "$(cat "$key_file")" >> "$ws/.gitlab-ci-local-variables.yml"
}
capstone_key() { cat "$COURSE_ROOT/.course/capstone-api-key" 2>/dev/null; }
