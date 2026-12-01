## Hint 1
Order: (1) `terraform init` and `terraform apply` with the starter as it is, so the state is local in `terraform.tfstate`. (2) Add the `backend "kubernetes"` block. (3) `terraform init -migrate-state` asks "copy existing state to the new backend?", and you answer yes. (4) `terraform plan` shows no changes. Do this in both folders.

## Hint 2
`kubectl -n tf-state get secrets,leases` shows the state Secret. While a `terraform apply` is waiting for your "yes", a Lease (the lock) appears. Try running `terraform plan` from a second terminal at that moment.

## Hint 3
`.gitignore`: `.terraform/`, `*.tfstate`, `*.tfstate.*`, `crash.log`. Do commit `.terraform.lock.hcl`: it pins the provider versions and checksums.
