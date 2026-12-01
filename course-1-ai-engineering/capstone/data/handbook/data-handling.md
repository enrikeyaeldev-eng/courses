# Data Handling

## Personal data

The gateway removes email addresses, phone numbers, card numbers and CURP codes from prompts before they reach an external provider. This is a safety net: names, addresses and free-text descriptions of people are not detected, so teams must still avoid sending personal data they do not need.

## Retention

Prompt and response text is not stored by default. Token counts, model names and costs are kept for 13 months for billing. Traces keep prompt text only when a team turns on content logging for debugging, and only for 7 days.

## Choosing a provider

Use the local models for anything containing customer data. Cloud providers may be used for public or synthetic data. When in doubt, ask the security team before sending data outside the company network.
