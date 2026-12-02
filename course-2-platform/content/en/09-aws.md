---
title: "9 · AWS (optional, paid)"
module: M9
minutes: 450
---

# 9 · AWS: the same platform on EKS (optional, PAID)

**English** · [Español](../es/09-aws.md)

> ### 💸 This module costs real money
>
> | While the lab infrastructure is up | ≈ **US$0.30–0.35 per hour** |
> |---|---|
> | One 3-hour session, torn down afterwards | ≈ **US$1–2** |
> | **Forgotten for a month** | ≈ **US$230–250** |
>
> EKS control plane US$0.10/h (US$0.60/h on extended-support versions) · 2 × t3.small nodes · public IPv4 US$0.005/h each · ECR US$0.10/GB-month · Secrets Manager US$0.40/secret-month. No NAT gateway (it would add US$0.045/h + US$0.045/GB). List prices, us-east-2, December 2026.
>
> **End every session with `course aws teardown`.** Its last step is a leftovers scan that fails if anything billable remains. Everything else in the course is free; skipping this module costs you nothing on the minimum path.

## Warm-up

1. What does a remote backend add over a local state file?
2. In Terraform, how do you make an input fail fast when it is out of range?
3. Why deploy by digest?

<details><summary>Answers</summary>

1. Shared access and locking, so two applies cannot run at once (and the state is not lost with your laptop).
2. A `validation` block on the variable.
3. A digest is immutable: exactly the bytes you tested and scanned are what runs.

</details>

## Why this matters

kind taught you Kubernetes; employers run it on managed clouds. On AWS, three new things matter: **identity** (who may do what: IAM), **the network** (VPC, subnets, how pods reach the internet), and **money** (everything is billed by the hour). The Terraform and Helm skills carry over unchanged. Only the providers and the bill are new.

## Concepts

- **Account guardrails first**: never use the root user; use IAM Identity Center (SSO) or an IAM user with MFA; create a **budget alarm** before anything else. Budgets *alert*, they do not stop spending.
- **VPC**: your private network. Public subnets route to an **internet gateway**. Private subnets usually need a **NAT gateway** (≈US$33/month) to reach the internet. To stay cheap, the lab puts nodes in public subnets with public IPs and tight security groups. That is fine for a lab and wrong for production.
- **EKS**: AWS runs the control plane; your nodes run in a **managed node group**. **Access entries** (authentication mode `API`) map IAM identities to Kubernetes permissions; they replace the old `aws-auth` ConfigMap.
- **Least privilege**: the node role gets only `AmazonEC2ContainerRegistryPullOnly` for images, so it can pull and never push.
- **ECR**: a private registry. Use **immutable tags** and **scan on push**.
- **Secrets Manager**: Terraform creates the secret's *container*; the *value* is put there by a person or a pipeline, never written in code. Reading it into a Kubernetes Secret with Terraform puts the value into Terraform's state. The production answer is the **External Secrets Operator** or the **Secrets Store CSI driver** with **EKS Pod Identity**, so the value goes straight from AWS to the pod.
- **Leftovers**: things Kubernetes creates on AWS for you (load balancers for `type: LoadBalancer` Services, EBS volumes for PVCs) are *not* in Terraform's state. Delete them *before* destroying the cluster.

<a id="lab-91"></a>

## Lab 9.1: account guardrails (1 h, free)

Log in with the AWS CLI (`aws configure sso`), confirm you are not root, and create a monthly budget of US$10 with an *actual* alert at 50 % and a *forecast* alert at 100 %, in Terraform.

<a id="lab-92"></a>

## Lab 9.2: VPC, EKS and ECR (3 h, ≈US$1)

`course start 9.2` copies `platform/aws/terraform/` into your workspace. Read it file by file. Run `terraform plan -out=tfplan` and answer `plan-notes.md` **from the plan**, *before* you pay for anything. Then apply (≈15 min), and connect with `aws eks update-kubeconfig … --alias course-eks`.

<a id="lab-93"></a>

## Lab 9.3: deploy from ECR with Secrets Manager (2.5 h, ≈US$1)

Push the gateway to ECR (build for `linux/amd64`), put an API key into Secrets Manager, read it into a Kubernetes Secret with Terraform, and deploy the chart. The checker expects 401 without the key and 200 with it.

<a id="lab-94"></a>

## Lab 9.4: prove the teardown (1 h)

`course aws teardown` deletes LoadBalancer Services and PVCs first, then destroys 9.3 and 9.2, and runs `course aws leftovers`. The lab passes only when the scan finds nothing. Check the Billing console the next day too.

## Retrieval check

1. Why create the budget alarm before anything else, and what does it *not* do?
2. What does the lab give up by having no NAT gateway, and what would production do instead?
3. What replaced the `aws-auth` ConfigMap?
4. Why `AmazonEC2ContainerRegistryPullOnly` and not a broader ECR policy?
5. Where does the API key's value end up when Terraform reads it into a Kubernetes Secret, and what avoids that?
6. Name two AWS resources that `terraform destroy` may miss after you use Kubernetes on EKS.

<details><summary>Answers</summary>

1. To be warned early if something keeps running. It does not stop or cap spending.
2. Private subnets. Production puts nodes in private subnets behind NAT gateways (or VPC endpoints).
3. EKS access entries (authentication mode `API`).
4. Least privilege: nodes only need to pull images, so a compromised node cannot push malicious ones.
5. In Terraform's state (and in the Kubernetes Secret). External Secrets or the Secrets Store CSI driver with Pod Identity.
6. Load balancers created for `type: LoadBalancer` Services, and EBS volumes created for PVCs (also log groups, ENIs, Elastic IPs).

</details>

**Further reading:** [EKS best practices guide](https://docs.aws.amazon.com/eks/latest/best-practices/introduction.html) · [EKS pricing](https://aws.amazon.com/eks/pricing/) · [AWS Budgets](https://docs.aws.amazon.com/cost-management/latest/userguide/budgets-managing-costs.html)
