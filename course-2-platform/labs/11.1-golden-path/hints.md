## Hint 1
Run everything from `workspace/11.1/`: `bash platform/golden-path/scaffold.sh hello 1.0.0`, then `mv incoming/hello/Dockerfile services/hello/`. Look at what the scaffold changed: `git status` and `git diff`.

## Hint 2
`gitlab-ci-local build-hello scan-hello` builds and scans the image. Then `terraform -chdir=services/hello/deploy init` and `terraform -chdir=services/hello/deploy apply`. If the plan fails validation, read the message: the module's rules are the platform's opinions.

## Hint 3
Count the commands it took. That number, and what confused you, is the feedback the platform team needs. Write it down while it is still fresh.
