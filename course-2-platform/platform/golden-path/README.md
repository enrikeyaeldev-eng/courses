# Golden path: ship a new web service in four steps

The platform team's paved road. You get a hardened Deployment, a Service, a route on the shared Gateway, a
PodDisruptionBudget, an image build with a vulnerability gate, and Terraform-managed releases, without writing
any of it yourself.

1. `bash platform/golden-path/scaffold.sh <name>`, which creates `services/<name>/` and adds your service to `.gitlab-ci.yml`
2. Put your `Dockerfile` in `services/<name>/` (it must listen on port 8080, run as non-root, and answer the probe path)
3. Run the pipeline (`gitlab-ci-local build-<name> scan-<name>`), which builds and scans `<registry>/<name>:<version>`
4. Run `terraform -chdir=services/<name>/deploy init` and then `apply`, and your service is live at `http://<name>.<domain>:8088`

| Piece | Path | What it encodes |
|---|---|---|
| Chart | `chart/web-service` | non-root, read-only root FS, probes, requests/limits, PDB, HTTPRoute |
| Terraform module | `terraform/web-service` | validated inputs (name, version, hostname, replicas) → Helm release |
| CI template | `ci/web-service.yml` | build, Trivy gate, version tag (spec:inputs) |
