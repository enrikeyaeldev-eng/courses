#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
NS=lab-3-1
section "Objects"
k get ns $NS >/dev/null 2>&1 && pass "namespace $NS exists" || bail "namespace $NS not found" "kubectl apply -f workspace/3.1/"
k -n $NS get deploy ai-gateway >/dev/null 2>&1 || bail "deployment ai-gateway not found" "kubectl apply -f workspace/3.1/"
img=$(k -n $NS get deploy ai-gateway -o jsonpath='{.spec.template.spec.containers[0].image}')
case "$img" in localhost:5001/ai-gateway:*) pass "image $img comes from the course registry" ;; *) fail "image is '$img'" "Use localhost:5001/ai-gateway:1.0.0" ;; esac
want=$(k -n $NS get deploy ai-gateway -o jsonpath='{.spec.replicas}')
[ "${want:-0}" -ge 2 ] && pass "$want replicas requested" || fail "only ${want:-0} replica(s) requested" "spec.replicas: 2"
section "Health"
if wait_until 90 deployment_available $NS ai-gateway 2; then pass "2 pods ready"; else
  fail "pods are not ready" "kubectl -n $NS get pods   then   kubectl -n $NS describe pod <name>   (read Events at the bottom)"
  k -n $NS get pods 2>/dev/null | sed 's/^/      /'
fi
eps=$(k -n $NS get endpointslices -l kubernetes.io/service-name=ai-gateway -o jsonpath='{range .items[*].endpoints[*]}{.addresses[0]}{"\n"}{end}' 2>/dev/null | grep -c .)
[ "$eps" -ge 2 ] && pass "service ai-gateway has $eps endpoints" || fail "service ai-gateway has $eps endpoints" "The Service selector must match the Pod labels: kubectl -n $NS get pods --show-labels"
port_forward $NS svc/ai-gateway 80
c=$(http_code "http://127.0.0.1:$PF_PORT/healthz")
[ "$c" = 200 ] && pass "traffic through the Service reaches the app (port-forward → /healthz)" || fail "GET /healthz through the Service returned $c" "kubectl -n $NS port-forward svc/ai-gateway 8080:80  then  curl localhost:8080/healthz"
stop_port_forward
finish
