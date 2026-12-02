resource "helm_release" "gateway" {
  name             = var.name
  namespace        = var.namespace
  create_namespace = true
  chart            = var.chart_path
  wait             = true
  timeout          = 180

  values = [yamlencode({
    image        = { tag = var.image_tag }
    replicaCount = var.replicas
    route        = { enabled = true, hostname = var.hostname }
  })]
}
