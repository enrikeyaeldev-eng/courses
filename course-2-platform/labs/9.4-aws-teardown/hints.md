## Hint 1
`course aws teardown` deletes LoadBalancer Services and PVCs, destroys workspace/9.3, then workspace/9.2, and finally runs the leftovers scan. If the destroy fails halfway, run it again: Terraform continues from the state.

## Hint 2
Anything the scan still lists was created outside Terraform (by Kubernetes or by hand). Delete it with the command the scan prints, then run `course check 9.4` again. Finish by checking the Billing console the next day.
