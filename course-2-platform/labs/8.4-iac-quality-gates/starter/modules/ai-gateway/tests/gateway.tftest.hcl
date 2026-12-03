# TODO 2: unit tests for the module — no cluster needed, thanks to a mock provider.
#   * mock_provider "helm" {}        → Terraform fakes the provider; nothing is installed
#   * variables { … }                → valid default inputs for every run
#   * run "passes_inputs_to_chart"   → command = plan; assert that
#        - helm_release.gateway.namespace equals var.namespace
#        - yamldecode(helm_release.gateway.values[0]).route.hostname equals var.hostname
#        - output.url equals "http://<hostname>:8088"
#   * run "rejects_latest_tag"       → command = plan, image_tag = "latest",
#                                      expect_failures = [var.image_tag]
