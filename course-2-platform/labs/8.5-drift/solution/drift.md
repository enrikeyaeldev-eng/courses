# Drift report

| What changed (from `plan -refresh-only`) | Accept or revert? | Why |
|---|---|---|
| Deployment ai-gateway replicas 2 → 3 | Accept — `replicas` default is now 3 | On-call scaled up for a traffic spike (see the annotation); policy says their scaling stands. |
| Namespace lab-8-5 lost label `cost-center` | Revert — `terraform apply` puts it back | Cost-center labels are mandatory; removing it breaks cost reports. |
