## Hint 1
Each `notification { … }` block has `comparison_operator = "GREATER_THAN"`, `threshold` (a number), `threshold_type = "PERCENTAGE"`, `notification_type` (`ACTUAL` or `FORECASTED`) and `subscriber_email_addresses = [var.email]`.

## Hint 2
`terraform apply -var email=you@example.com`. AWS sends no confirmation email for budget alerts, so check the budget in the Billing console → Budgets.
