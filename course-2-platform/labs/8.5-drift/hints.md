## Hint 1
`terraform plan -refresh-only` lists what changed outside Terraform without proposing to undo anything. You will see two changes. Read the Deployment's annotations to find out who changed the replicas and why.

## Hint 2
To accept a change, edit the code so it matches reality (`default = 3`). To revert a change, leave the code alone and run `terraform apply`. In both cases, `terraform plan` must end with "No changes".
