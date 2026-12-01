. "$COURSE_ROOT/bin/lib.sh"
k apply -f ollama.yaml && k -n ollama rollout status sts/ollama --timeout=300s && k -n ollama wait --for=condition=complete job/pull-model --timeout=900s
h upgrade --install lab53 "$COURSE_ROOT/platform/charts/ai-gateway" -n lab-5-3 --create-namespace -f values-lab53.yaml --wait --timeout 5m
