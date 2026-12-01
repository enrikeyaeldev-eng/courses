## Hint 1
Start from the evidence: `kubectl -n lab-5-2 describe pod -l app=inference`. The last Event lists every reason the scheduler rejected the node, such as "untolerated taint" or "Insufficient example.com/gpu". Fix one reason at a time.

## Hint 2
Compare with the node: `kubectl describe node course-control-plane` shows the Labels, the Taints and, under Capacity/Allocatable, `example.com/gpu: 1`. Your pod needs a `nodeSelector` that matches the label and a `tolerations` entry that matches the taint (key, value, effect).

## Hint 3
`resources.limits["example.com/gpu"]: 1`. Extended resources are whole numbers, cannot be overcommitted, and are never shared between pods. The checker then starts a second GPU pod, which must stay Pending.
