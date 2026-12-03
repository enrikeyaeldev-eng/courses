resource "helm_release" "gateway" {
  name             = var.name
  namespace        = var.namespace
  create_namespace = true
  chart            = var.chart_path
  wait             = true
  timeout          = 180

  # TODO 3: pass the inputs to the chart as values:
  #         image.tag, replicaCount, route.enabled = true, route.hostname
  #         (values = [yamlencode({ ... })] keeps types right)
}
