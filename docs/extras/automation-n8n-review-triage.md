# Automation idea: AI triage of station reviews and support messages (n8n)

**Problem.** Users leave reviews after services (`history/review_sheet`) and write to support (help & support pages). Bad experiences (a damaged car, a wrong charge, a closed station shown as open) are buried among the 5-star "great wash" reviews. Ops finds them late, and the station never hears about them.

**Goal.** Every negative or risky message reaches the right person **within 15 minutes**, with a suggested reply. Positive ones are summarised weekly for stations.

```mermaid
flowchart LR
  A[".NET API webhook<br/>review.created / support.created"] --> B[n8n: Webhook trigger<br/>HMAC signature check]
  B --> C[Mask PII<br/>plate, phone, names]
  C --> D["LLM via OpenRouter<br/>classify: sentiment, category,<br/>severity, language · JSON schema"]
  D --> E{severity}
  E -- high --> F["Slack #ops-urgent + ticket<br/>with draft reply"]
  E -- medium --> G[Ops queue in the admin panel<br/>via the .NET API]
  E -- low/positive --> H[Weekly station digest]
  F & G & H --> I[".NET API: store the classification<br/>(audit + metrics)"]
```

**Design choices**
- **Trigger from the .NET API** (webhook on create). n8n never reads Supabase directly, which respects the "all business data through the API" rule.
- **PII masked before the LLM**; only the review text, the service category and the station id are sent. The OpenRouter key lives in n8n credentials.
- **Structured output** (a JSON schema: `sentiment`, `category` ∈ {quality, price, damage, wait_time, app_bug, other}, `severity` ∈ {low, medium, high}, `summary_tr`, `draft_reply_tr`). Invalid JSON → retry once → falls into the "medium" queue (fail safe, never dropped).
- **Human in the loop**: draft replies are suggestions; a person sends them. Nothing is auto-posted to users.
- **Cheap model first** (a small model for classification); escalate to a larger model only for `high` drafts.

**Metrics**: median time from a negative review to the first ops action (target < 15 min in working hours); classification precision on a 50-item labelled set (target ≥ 90% for `high`); weekly digest open rate by stations.

**Effort**: about 1 day for the n8n flow + 1 API webhook + 1 admin queue view. A good first n8n use case because it is read-and-route: low risk, visible value.
