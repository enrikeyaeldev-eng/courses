## Pista 1
`resources:` va dentro del contenedor, junto a `ports:`. `kubectl -n lab-4-2 describe hpa ai-gateway` explica en palabras simples por qué no puede calcular una métrica.

## Pista 2
Genera el HPA: `kubectl -n lab-4-2 autoscale deployment ai-gateway --min=2 --max=5 --cpu=70% --dry-run=client -o yaml > workspace/4.2/hpa.yaml` (kubectl más viejo: `--cpu-percent=70`).

## Pista 3
La utilización se mide contra el *request*. Con `cpu: 100m` pedido y objetivo de 70 %, el HPA agrega pods cuando el pod promedio usa más de 70m de CPU. Obsérvalo: `kubectl -n lab-4-2 get hpa -w`.
