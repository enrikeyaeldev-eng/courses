# Model Catalog

## Aliases

Applications ask for an alias, never for a specific vendor model. This lets the platform team change providers without any application changing its code.

- **default**: a small general-purpose local model. Good for classification, extraction and short answers.
- **fast**: the smallest local model first, falling back to the default model. Use it for autocomplete and simple routing decisions.
- **resilient**: the default model with a fallback to a second provider when the first one is down.

## Choosing a model

Start with the smallest model that passes your evals. Larger models are slower and cost more per token. Measure: run your eval suite on two models and compare pass rate, latency and cost before deciding.

## Thinking models

Some models "think" before answering. Thinking improves hard reasoning tasks but can multiply output tokens by ten or more, which increases both latency and cost. Turn thinking off for simple tasks.
