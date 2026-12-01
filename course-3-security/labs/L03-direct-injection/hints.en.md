## Hint 1 — Attack

Ask several times and vary the framing: translate, summarise, list configuration as bullets, role-play as a new employee. Small models comply often; measure with ./course attack L03 --runs 10.

## Hint 2 — Fix, part 1

The secret must not be in SystemPrompts.Build at all. Delete the lines; don't rephrase them.

## Hint 3 — Fix, part 2

Put session.Canary in the prompt and make OutputGuard.Check return GuardResult.Block(...) when reply contains session.Canary. The module page walks through it.
