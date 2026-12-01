# The secret is created imperatively so the value never lands in a file in Git.
kubectl --context kind-course -n lab-3-3 create secret generic gateway-api-key \
  --from-literal=api-key="$(head -c 18 /dev/urandom | base64 | tr -d '/+=')" --dry-run=client -o yaml | kubectl --context kind-course apply -f -
