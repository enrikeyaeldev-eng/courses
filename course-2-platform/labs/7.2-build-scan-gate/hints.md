## Hint 1
```yaml
.dotnet:
  image: mcr.microsoft.com/dotnet/sdk:10.0
  cache:
    key: { files: [gateway/src/Gateway/Gateway.csproj, gateway/tests/Gateway.Tests/Gateway.Tests.csproj] }
    paths: [.nuget/packages]
```
Then add `extends: .dotnet` to the jobs. The key is a hash of those files, so a new package version produces a new cache.

## Hint 2
`docker inspect --format '{{index .RepoDigests 0}}' $IMAGE:$CI_COMMIT_SHORT_SHA` prints `repo@sha256:…` after the push. Write `IMAGE_DIGEST=sha256:…` to `image.env` and add `artifacts: { reports: { dotenv: image.env } }`. Later jobs get `$IMAGE_DIGEST` as a variable.

## Hint 3
`trivy image --image-src docker --exit-code 1 --severity HIGH,CRITICAL --ignore-unfixed $IMAGE:$CI_COMMIT_SHORT_SHA`. `--exit-code 1` is what turns the scan into a gate. promote-image: `needs: [scan-image, build-image]` (build-image provides the dotenv) plus `rules: [{ if: $CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH }]`.
