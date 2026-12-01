#!/usr/bin/env bash
. "$COURSE_ROOT/bin/lib.sh"
need_cluster
NS=lab-4-3
section "Objects"
[ "$(k -n $NS get svc qdrant -o jsonpath='{.spec.clusterIP}' 2>/dev/null)" = None ] && pass "qdrant Service is headless" || fail "qdrant Service is not headless" "spec.clusterIP: None (you may need to delete and recreate the Service — clusterIP is immutable)"
vct=$(k -n $NS get sts qdrant -o jsonpath='{.spec.volumeClaimTemplates[0].metadata.name}' 2>/dev/null)
[ -n "$vct" ] && pass "StatefulSet has a volumeClaimTemplate '$vct'" || fail "no volumeClaimTemplates" "TODO 2 (volumeClaimTemplates is also immutable: kubectl -n $NS delete sts qdrant, then apply)"
mnt=$(k -n $NS get sts qdrant -o jsonpath='{.spec.template.spec.containers[0].volumeMounts[*].mountPath}' 2>/dev/null)
case " $mnt " in *" /qdrant/storage "*) pass "volume mounted at /qdrant/storage" ;; *) fail "nothing mounted at /qdrant/storage" ;; esac
phase=$(k -n $NS get pvc "${vct:-data}-qdrant-0" -o jsonpath='{.status.phase}' 2>/dev/null)
[ "$phase" = Bound ] && pass "PVC ${vct:-data}-qdrant-0 is Bound" || fail "PVC ${vct:-data}-qdrant-0 is '${phase:-missing}'" "kubectl -n $NS get pvc"
section "Data survives pod deletion"
wait_until 120 sh -c "[ \"\$(kubectl --context $KCTX -n $NS get sts qdrant -o jsonpath='{.status.readyReplicas}')\" = 1 ]" || bail "qdrant not ready" "kubectl -n $NS describe pod qdrant-0"
wait_until 90 deployment_available $NS ai-gateway 1 || bail "gateway not ready" "kubectl -n $NS logs deploy/ai-gateway"
port_forward $NS svc/ai-gateway 80; B="http://127.0.0.1:$PF_PORT"
http_body "$B/v1/rag/documents" -X POST -H 'content-type: application/json' -d '{"documents":[{"id":"persist","text":"statefulsets keep their volumes across restarts"}]}' >/dev/null
stop_port_forward
k -n $NS delete pod qdrant-0 --wait=true >/dev/null 2>&1
info "deleted pod qdrant-0; waiting for the StatefulSet to recreate it…"
wait_until 150 sh -c "[ \"\$(kubectl --context $KCTX -n $NS get pod qdrant-0 -o jsonpath='{.status.containerStatuses[0].ready}' 2>/dev/null)\" = true ]"
wait_until 60 deployment_available $NS ai-gateway 1
port_forward $NS svc/ai-gateway 80; B="http://127.0.0.1:$PF_PORT"
ans=""
for i in 1 2 3 4 5 6; do ans=$(http_body "$B/v1/rag/query" -X POST -H 'content-type: application/json' -d '{"query":"statefulsets volumes","top_k":1}'); [ "$(jq -r '.matches[0].id // ""' <<<"$ans" 2>/dev/null)" = persist ] && break; sleep 5; done
stop_port_forward
[ "$(jq -r '.matches[0].id // ""' <<<"$ans" 2>/dev/null)" = persist ] && pass "document still found after qdrant-0 was deleted and recreated" || fail "document lost when the pod was recreated" "Without a PersistentVolume the data lived in the container's writable layer. Response: ${ans:0:120}"
finish
