# n8n automations

Automations that run **outside the app**, built with n8n. Both workflows are importable (n8n → *Workflows → Import from file*) and ship **inactive**, with empty credentials.

| Workflow | File | AI? | Purpose |
|---|---|---|---|
| ⭐ **Review & support triage** | [review-triage.workflow.json](review-triage.workflow.json) | ✅ LLM via OpenRouter | Every negative or risky review/support message reaches ops in minutes, with a summary and a draft reply |
| Service right request reminders | [service-right-request-escalation.workflow.json](service-right-request-escalation.workflow.json) | – | Reminds fleet managers about pending right requests (24 h, by e-mail or **SMS**) and escalates (72 h). Part of the [first fix](../../docs/first-fix.md) |

## Rules all n8n workflows follow
1. **n8n never touches Supabase or the database.** In: signed webhooks from the .NET API. Out: calls to the .NET API with a scoped service token. This respects the architecture rule "all business data flows through the .NET API".
2. **PII is masked before any LLM call** (plates, phones, e-mails), and execution data of successful runs is not stored (`saveDataSuccessExecution: none`).
3. **User-facing messages are sent by the API**, not by n8n. The API owns contact data, consent (İYS/KVKK) and idempotency.
4. **AI output is validated** (JSON schema check). On failure → fail safe to human review, never dropped.
5. **Humans stay in the loop**: drafted replies are suggestions; nothing is auto-posted to users.
6. Credentials live in n8n's credential store. These files contain **no keys** (`"id": ""`).

---

## 1. AI triage of station reviews and support messages ⭐

**Problem.** Users leave reviews after services and write to support. Bad experiences (a damaged car, a wrong charge, a closed station shown as open) are buried among the 5-star "great wash" reviews. Ops finds them late, and the station never hears about them.

**Goal.** Every negative or risky message reaches the right person **within 15 minutes**, with a suggested reply. Positive ones are summarised weekly for stations.

```mermaid
flowchart LR
  A[".NET API webhook<br/>review.created / support.created"] --> B["Verify HMAC +<br/>mask PII"]
  B --> C["Classify via OpenRouter<br/>JSON: sentiment · category ·<br/>severity · summary · draft reply"]
  C --> D["Validate output<br/>(fallback → medium)"]
  D --> E{severity}
  E -- high --> F["Slack #ops-urgent<br/>+ draft reply"]
  E -- medium --> G[Ops queue in admin panel]
  E -- low --> H[Weekly station digest]
  F & G & H --> I[".NET API: store triage<br/>(audit + metrics)"]
```

**Design choices**
- **Triggered by the .NET API** (a webhook on create, signed with HMAC `x-otogpt-signature`).
- **Prompt-injection safe**: the system prompt says that user text is data; output is JSON-only and schema-validated.
- **Cheap model first** (`OPENROUTER_TRIAGE_MODEL`, default a small model, `temperature: 0`). The prompt version is stored with each result (`review-triage@1`), so quality can be compared over time.
- **Severity = high** for vehicle damage, safety, wrong charges or legal threats.

**Metrics**: median time from a negative review to the first ops action (target < 15 min in working hours); precision of `high` on a 50-item labelled set (target ≥ 90%); share of fallbacks (< 2%); weekly digest open rate by stations.

**Effort**: about 1 day: this workflow + 1 API webhook + 1 internal endpoint + an ops queue view in the admin panel.

## 2. Service right request reminders and escalation
Runs every hour in working hours (Mon–Fri 09–19, Europe/Istanbul). It asks the API for requests pending > 24 h and calls the API to send a **reminder** (24 h) or an **escalation to the backup approver** (72 h). The API sends it on the approver's channel (**e-mail or SMS**, configured per company), so a fleet manager who never opens the app is still reminded by SMS. The API makes each stage idempotent, so re-runs never double-send. Spec: [service right requests §4.4](../../docs/features/service-right-requests/spec.md).

## Setup
| n8n env var / credential | What |
|---|---|
| `OTOGPT_API_URL` | Dev/staging API base URL |
| `OTOGPT_WEBHOOK_SECRET` | Shared HMAC secret with the API |
| `OPENROUTER_TRIAGE_MODEL` | Optional model id override |
| `NODE_FUNCTION_ALLOW_BUILTIN=crypto` | Lets the Code node verify signatures |
| Credential "OpenRouter API key" | Header auth: `Authorization: Bearer …` |
| Credential "OtoGPT API (n8n service token)" | Header auth, a token scoped to `/v1/internal/*` only |
| Credential "Slack (OtoGPT ops)" | Slack app with `chat:write` to `#ops-urgent` |

**API work needed** (tasks for `backend-dev`): the webhook outbox for `review.created` / `support.created` / `service_right_request.created`; `POST /v1/internal/reviews/{id}/triage`; `GET /v1/internal/service-right-requests`; `POST /v1/internal/service-right-requests/{id}/reminders`.
