# API Usage Policy

This handbook describes how teams use the internal AI gateway. It is fictional sample content for the course.

## Who can get an API key

Any product team can request a gateway API key. Each key belongs to one application, not to a person. Keys are issued by the platform team within two working days.

## Rate limits

Each key has a default limit of 60 requests per minute. Short bursts are allowed, but the average rate must stay under the limit. When the limit is exceeded, the gateway answers with HTTP 429 and a Retry-After header saying how many seconds to wait.

Teams that need more than 300 requests per minute must open a capacity request at least one week in advance.

## Monthly budgets

Every key has a monthly budget in US dollars. The default budget is 10 USD. Local models cost nothing and never use the budget. When the budget is used up, the gateway answers with HTTP 402 until the first day of the next month (UTC).

## Forbidden uses

- Sending passwords, API keys or customer card numbers to any model.
- Automated decisions about hiring, credit or medical care without human review.
- Generating content that impersonates a real person.
