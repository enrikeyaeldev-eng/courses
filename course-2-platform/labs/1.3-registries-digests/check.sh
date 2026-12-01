#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need docker curl
[ "$(http_code "http://${REGISTRY}/v2/")" = 200 ] || bail "registry not running at $REGISTRY" "course cluster registry"
section "Tags in the registry"
for t in 1.3.0 1.3.1 1.3; do
  if registry_has ai-gateway "$t"; then pass "ai-gateway:$t exists"; else fail "ai-gateway:$t not found in the registry" "Did you push it? curl http://$REGISTRY/v2/ai-gateway/tags/list"; fi
done
d130=$(registry_digest ai-gateway 1.3.0); d131=$(registry_digest ai-gateway 1.3.1); d13=$(registry_digest ai-gateway 1.3)
section "Digests"
if [ -n "$d130" ] && [ -n "$d131" ] && [ "$d130" != "$d131" ]; then pass "1.3.0 and 1.3.1 are different images"; else fail "1.3.0 and 1.3.1 have the same digest" "Build 1.3.1 with a different --build-arg APP_VERSION so the image content changes."; fi
if [ -n "$d13" ] && [ "$d13" = "$d131" ]; then pass "the floating tag 1.3 now points at 1.3.1"; else fail "tag 1.3 does not point at 1.3.1" "Tag the 1.3.1 build as :1.3 too and push it — that is what 'moving a tag' means."; fi
want=$(tr -d ' \r\n' < digest.txt 2>/dev/null)
case "$want" in
  sha256:*) if [ "$want" = "$d130" ]; then pass "digest.txt holds the digest of 1.3.0"; else fail "digest.txt ($want) is not the digest of 1.3.0 ($d130)" "docker inspect --format '{{index .RepoDigests 0}}' $REGISTRY/ai-gateway:1.3.0"; fi ;;
  *) fail "digest.txt does not contain a sha256:... digest" "TODO 3 in steps.sh" ;;
esac
if [ -n "$d130" ] && [ "$(http_code "http://${REGISTRY}/v2/ai-gateway/manifests/${d130}" -H 'Accept: application/vnd.oci.image.index.v1+json, application/vnd.oci.image.manifest.v1+json, application/vnd.docker.distribution.manifest.v2+json')" = 200 ]; then
  pass "the original 1.3.0 image is still pullable by digest, even though tag 1.3 moved"
fi
finish
