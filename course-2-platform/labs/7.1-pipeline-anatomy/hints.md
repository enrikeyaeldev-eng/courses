## Hint 1
`gitlab-ci-local --preview` prints the pipeline exactly as GitLab would see it, and it is validated against GitLab's schema. Run it after each TODO. `gitlab-ci-local --list` shows which jobs would run.

## Hint 2
```yaml
workflow:
  rules:
    - if: $CI_PIPELINE_SOURCE == "merge_request_event"
    - if: $CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH
    - if: $CI_COMMIT_TAG
```
A pipeline is created if any rule matches. If none match, no pipeline is created.

## Hint 3
```yaml
  artifacts:
    when: always
    paths: [TestResults/]       # keep the file (download it; gitlab-ci-local only exports paths)
    reports:
      junit: TestResults/junit.xml
```
`needs: []` means "depends on nothing", so the job starts right away instead of waiting for the earlier stages.
