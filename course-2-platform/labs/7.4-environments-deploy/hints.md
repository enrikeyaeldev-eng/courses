## Hint 1
```yaml
  environment:
    name: staging
    url: http://staging.lab74.localhost:8088
  rules:
    - if: $CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH
```
On GitLab.com, the environment appears under Operate → Environments, with a link to the URL and a deployment history.

## Hint 2
In production, put `when: manual` *inside* the rule: `- if: $CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH` and on the next line `when: manual`. Add `needs: [deploy-staging]` so production can only follow a good staging deploy.

## Hint 3
`resource_group: production` makes GitLab queue concurrent deploy jobs for that group instead of running them in parallel. Two pipelines racing a `helm upgrade` is a classic broken release.
