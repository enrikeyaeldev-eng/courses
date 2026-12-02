mock_provider "helm" {}

variables {
  name       = "gw"
  namespace  = "team-a"
  image_tag  = "1.2.3"
  replicas   = 2
  hostname   = "gw.localhost"
  chart_path = "./chart"
}

run "passes_inputs_to_chart" {
  command = plan

  assert {
    condition     = helm_release.gateway.namespace == var.namespace
    error_message = "release must go to var.namespace"
  }
  assert {
    condition     = yamldecode(helm_release.gateway.values[0]).route.hostname == var.hostname
    error_message = "route.hostname must come from var.hostname"
  }
  assert {
    condition     = yamldecode(helm_release.gateway.values[0]).image.tag == "1.2.3"
    error_message = "image.tag must come from var.image_tag"
  }
  assert {
    condition     = output.url == "http://gw.localhost:8088"
    error_message = "url output is wrong"
  }
}

run "rejects_latest_tag" {
  command = plan
  variables {
    image_tag = "latest"
  }
  expect_failures = [var.image_tag]
}

run "rejects_too_many_replicas" {
  command = plan
  variables {
    replicas = 50
  }
  expect_failures = [var.replicas]
}
