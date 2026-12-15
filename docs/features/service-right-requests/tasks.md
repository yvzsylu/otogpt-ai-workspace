# Service right requests: task breakdown

Same format and rules as [maintenance reminders tasks](../maintenance-reminders/tasks.md). Run with `/start-task R01 service-right-requests`.
🧑 = human gate. Spec: [spec.md](spec.md).

| ID | Task | Repo | Agent | Depends on | Gate | Status |
|---|---|---|---|---|---|---|
| R01 | Discovery: the existing `ServiceRight` model (quantity, period), maintenance request flow, who the fleet approvers are; draft `contracts/service-right-requests.openapi.yaml` | workspace + api (read) | planner | – | 🧑 contract | todo |
| R02 | Domain: `ServiceRightRequest` aggregate + status transitions (pending → approved / rejected / cancelled), one open request per vehicle + service | api | backend-dev | R01 | – | todo |
| R03 | EF Core configuration + migration `AddServiceRightRequests` | api | backend-dev | R02 | 🧑 migration | todo |
| R04 | Commands/queries: create, cancel, approve (**creates the ServiceRight in the same transaction**), reject (reason required); company/driver authorization | api | backend-dev | R03 | – | todo |
| R05 | Endpoints + integration tests (AC-3, AC-5, AC-6, AC-7 cross-company 404) | api | backend-dev | R04 | – | todo |
| **R05b** | **🧑 DECISION, agent must stop and ask**: which approval channels to enable first (panel / e-mail link / SMS reply / SMS link), the default approver and delegate rules, SMS provider. The agent presents the options from spec §4.5 with their cost and effort and waits; it does **not** assume the panel/app flow | workspace | planner | R05 | 🧑 product + ops | todo |
| R06 | Signed one-click approval link (single use, 72 h) + manager e-mail; webhook outbox `service_right_request.created` for n8n | api | backend-dev | R05 | 🧑 security review | todo |
| R06b | **SMS channel**: `ISmsSender` port + provider adapter, outbound approval SMS (masked), inbound reply webhook (`EVET/HAYIR <code>`, sender number check, single use, 72 h), SMS link fallback, per-company channel setting, delegate approver (AC-11…AC-15) | api | backend-dev | R05b, R06 | 🧑 security review (messages real users) | todo |
| R07 | Internal endpoints for n8n (`GET pending`, `POST reminders` with idempotent stages) + import [the n8n workflow](../../../automations/n8n/service-right-request-escalation.workflow.json) in dev; reminders go out on the approver's channel (e-mail or SMS) | api + n8n | backend-dev | R06 | – | todo |
| R08 | Mobile: replace the dead-end sheet (`Bakım hakkınız tanımlı değil`) and the "Tanımlı değil" hero with **Hak talep et**; the request sheet; status card; "Taleplerim" list | mobile | mobile-dev | R05 | 🧑 UX review | todo |
| R09 | Mobile: push on decision → deep link into *Bakım talebi oluştur* / Lastik, pre-filled | mobile | mobile-dev | R08 | – | todo |
| R10 | Fleet manager panel: pending list (urgency, age), detail with remaining rights, approve/reject, bulk approve; **approval channel + delegate settings** per company | admin | admin-dev | R05 | – | todo |
| R11 | Events + metrics query (dead end → service conversion, time to decision) | api + mobile | backend-dev / mobile-dev | R09, R10 | – | todo |
| R12 | Pilot with 2–3 fleet customers behind a per-company flag | all | release (human-led) | all | 🧑 release | todo |

**Prompt for any tool**: `Run task R0x from docs/features/service-right-requests/tasks.md. Follow AGENTS.md. Tests first. Stop at 🧑 gates.`
