#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"; . "$COURSE_ROOT/bin/image-checks.sh"
need docker
[ -f Dockerfile ] || bail "workspace/1.2/Dockerfile is missing"
TAG=course-lab12

section "Dockerfile structure"
stages=$(grep -Eic '^[[:space:]]*FROM[[:space:]]' Dockerfile)
if [ "$stages" -ge 2 ]; then pass "multi-stage build ($stages stages)"; else fail "only one stage" "Build in an SDK stage, then COPY --from=build into a small runtime stage."; fi
last_from=$(grep -Ei '^[[:space:]]*FROM[[:space:]]' Dockerfile | tail -1)
case "$last_from" in
  *dotnet/sdk*) fail "the final image is based on the SDK" "The last FROM should be a runtime image, e.g. mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled" ;;
  *aspnet*chiseled*|*runtime-deps*chiseled*) pass "final stage uses a chiseled (distroless) runtime image" ;;
  *aspnet*) fail "final stage uses aspnet but not the chiseled variant" "Try the -noble-chiseled tag: no shell, no package manager, smaller attack surface." ;;
  *) fail "unexpected final base image: $last_from" "Use mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled" ;;
esac
csproj_line=$(grep -nE '^[[:space:]]*COPY[^#]*\.csproj' Dockerfile | head -1 | cut -d: -f1)
restore_line=$(grep -nE 'dotnet restore' Dockerfile | head -1 | cut -d: -f1)
src_line=$(grep -nE '^[[:space:]]*COPY[[:space:]]+(\.|src/?)[[:space:]]' Dockerfile | head -1 | cut -d: -f1)
if [ -n "$csproj_line" ] && [ -n "$restore_line" ] && [ -n "$src_line" ] && [ "$csproj_line" -lt "$restore_line" ] && [ "$restore_line" -lt "$src_line" ]; then
  pass "dependencies restored in their own cached layer (csproj → restore → source)"
else
  fail "restore is not cached separately from the source code" "COPY the .csproj first, RUN dotnet restore, THEN copy the rest — editing code must not re-download NuGet packages."
fi
if [ -f .dockerignore ] && grep -Eq '(^|/)bin/?$' .dockerignore && grep -Eq '(^|/)obj/?$' .dockerignore; then
  pass ".dockerignore excludes bin/ and obj/"
else
  fail ".dockerignore does not exclude bin/ and obj/" "Add lines like **/bin/ and **/obj/ (local build outputs bloat the context and can leak into the image)."
fi
if out=$(drun -i hadolint/hadolint:v2.15.1 hadolint --failure-threshold warning - < Dockerfile 2>&1); then
  pass "hadolint: no warnings"
else
  fail "hadolint found problems" "$(echo "$out" | head -3 | tr '\n' ' ')"
fi

section "Build and inspect"
ctx="$(mktemp -d)"; cp -R "$COURSE_ROOT/gateway/." "$ctx/"; rm -f "$ctx/.dockerignore"
[ -f .dockerignore ] && cp .dockerignore "$ctx/.dockerignore"
build_lab_image "$TAG" Dockerfile "$ctx" || { rm -rf "$ctx"; finish; }
rm -rf "$ctx"
size=$(docker image inspect -f '{{.Size}}' "$TAG")
mb=$((size / 1000000))
if [ "$mb" -le 200 ]; then pass "image size ${mb} MB (≤ 200 MB)"; else fail "image is ${mb} MB (must be ≤ 200 MB)" "The SDK alone is ~900 MB. Ship only the runtime + your published app."; fi
user=$(docker image inspect -f '{{.Config.User}}' "$TAG")
case "$user" in
  ""|root|0|0:0) fail "image runs as root (USER='${user}')" "Add USER \$APP_UID (the 'app' user, UID 1654, exists in .NET images)." ;;
  *) pass "image runs as non-root user '$user'" ;;
esac

section "Vulnerability scan (Trivy, fixable HIGH/CRITICAL)"
if out=$(drun -v /var/run/docker.sock:/var/run/docker.sock -v course-trivy-cache:/root/.cache/trivy aquasec/trivy:0.76.2 \
    image --quiet --scanners vuln --severity HIGH,CRITICAL --ignore-unfixed --exit-code 1 --format table "$TAG" 2>&1); then
  pass "no fixable HIGH or CRITICAL vulnerabilities"
else
  fail "Trivy found fixable HIGH/CRITICAL vulnerabilities (or could not run)" "Run it yourself to see the table: docker run --rm -v /var/run/docker.sock:/var/run/docker.sock aquasec/trivy:0.76.2 image $TAG"
fi

section "Run"
run_and_probe "$TAG" course-lab12
docker rm -f course-lab12 >/dev/null 2>&1
finish
