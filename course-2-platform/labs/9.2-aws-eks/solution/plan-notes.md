# Reading the plan before paying for it

1. About 24 resources (VPC, IGW, 2 subnets, route table + 2 associations, 2 IAM roles + 4 policy attachments, EKS cluster, access entry + policy association, node group, ECR repo + lifecycle policy).
2. EKS control plane US$0.10/h; 2 × t3.small ≈ US$0.042/h; public IPv4 on nodes US$0.005/h each; ECR storage per GB-month. Total ≈ US$0.30–0.35/h with the EKS-managed ENIs and addresses.
3. The node group's EC2 instances and their public IPv4 addresses, the ECR repository (storage), and any load balancer or EBS volume created by Kubernetes objects.
4. A NAT gateway costs US$0.045/h plus US$0.045/GB. Instead the nodes sit in public subnets with public IPs and security groups — fine for a short-lived lab, not for production, where nodes belong in private subnets.
