# Decision Log

Short records of architecture and design decisions, in the spirit of Architectural Decision Records (see Stage 5). Each entry becomes interview material, so write it while the reasoning is fresh.

## Entry Template

```text
### YYYY-MM-DD: Short title
Status: Open | Decided | Superseded
Context: What problem are we solving and what constraints apply?
Options: The realistic choices, one line each.
Decision: What was chosen.
Reason: Why. Cover cost, maintenance, scaling and team skills where they apply.
Consequences: What gets easier, what gets harder, what to revisit.
```

---

## Entries

### Planned 2027-01-20: Queue for slow LLM calls
Status: Open
Context: LLM calls are slow and can fail, so the natural-language-to-SQL flow should not block a web request.
Options: Azure Queue, or RabbitMQ on a VM.
Decision: Not made yet.
Reason: Compare on cost, maintenance effort, scaling and the team's existing skills.
Consequences: To be filled in.
