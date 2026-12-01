# Incident Runbook

## The gateway returns 503

1. Check the gateway's readiness endpoint: `GET /health/ready`.
2. Check whether the model provider is reachable. For local models, run `ollama list` on the host.
3. If one provider is down, aliases with a fallback keep working. Aliases with a single provider fail until it recovers.

## Responses suddenly got worse

1. Check whether the provider changed the model version behind an alias.
2. Run the eval suite and compare the pass rate with the last known good run.
3. If the pass rate dropped by more than 5 percentage points, roll the alias back to the previous model.

## Costs spiked

1. Open the usage report (`GET /v1/usage`) and find the key and model with the largest increase.
2. Look for tool-calling loops: each loop iteration sends the whole conversation again.
3. Lower the key's monthly budget while the team investigates.
