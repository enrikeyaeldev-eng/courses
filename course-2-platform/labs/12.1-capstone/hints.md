## Hint 1
Reuse your own work: unit-tests and build/scan come from 7.2, the deploy job from 7.4, and infra from 8.3. Get the pipeline green one job at a time: `gitlab-ci-local unit-tests`, then `gitlab-ci-local build-image scan-image`, then `gitlab-ci-local infra`, then `gitlab-ci-local --manual deploy deploy smoke`.

## Hint 2
In the infra job, `KUBE_CONFIG_PATH: $KUBE_CONFIG` makes both the kubernetes backend and the provider read the file variable, and `TF_VAR_api_key: $GATEWAY_API_KEY` feeds the sensitive variable. In the backend block, set only `secret_suffix`, `namespace` and `config_context`.

## Hint 3
Deploy by digest: `--set image.repository=$IMAGE --set image.digest=$IMAGE_DIGEST`. The digest comes from build-image's dotenv report, so list `build-image` in `needs`. With the namespace's ResourceQuota, every pod (including the `helm test` pod) must declare requests. The chart already does this.
