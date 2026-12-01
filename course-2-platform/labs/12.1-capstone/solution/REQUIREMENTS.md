# Capstone — requirements

Build the delivery path for the gateway, with less scaffolding than in the labs. Everything you need has already appeared in an earlier lab (the number in brackets).

**Pipeline** (`.gitlab-ci.yml`, run with `gitlab-ci-local`)
1. Unit tests with a JUnit report [7.1].
2. Build the image from `gateway/` and push `localhost:5001/capstone/ai-gateway:$CI_COMMIT_SHORT_SHA`; pass its **digest** to later jobs [7.2].
3. A Trivy gate: fixable HIGH/CRITICAL vulnerabilities stop the pipeline [7.2].
4. `infra`: `terraform apply` of `infra/` [8.x].
5. `deploy`: `helm upgrade --install capstone chart/ai-gateway -n capstone`, **by digest**, with automatic rollback on failure, as environment `production` with a manual gate and a `resource_group` [6.2, 7.4].
6. `smoke`: after the deploy, `helm test` passes and an authenticated chat request through `capstone.localhost` returns 200.

**Infrastructure** (`infra/`, Terraform or OpenTofu)
- State in the `kubernetes` backend (Secret `tfstate-default-capstone` in namespace `tf-state`) [8.3].
- Namespace `capstone`, labelled `course.platform/guardrails=enforced` (your release must pass the guardrails) [11.2].
- A `ResourceQuota` capping the namespace at 2 CPU and 2Gi of memory requests.
- Secret `gateway-api-key` (key `api-key`) from the CI variable `GATEWAY_API_KEY`. Never write it in a file in Git.

**Runtime**
- At least 2 replicas, a PodDisruptionBudget, probes, zero-downtime strategy [4.1, 10.3].
- Requests require the API key [3.3].
- Traces and metrics go to the in-cluster LGTM stack as service `ai-gateway-capstone` [10.1].

Inside job containers: the cluster API is reachable through the `KUBE_CONFIG` file variable, and the edge Gateway is at `http://course-control-plane:30080` (send the `Host:` header).
Done = `course check 12.1` passes. Then do the same with the Course 1 gateway (CAPSTONE.md → "Swap in your Course 1 gateway").
