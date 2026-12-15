# Feature spec: Service right requests (Hizmet hakkı talebi)

| | |
|---|---|
| Status | **Draft v1 (proposed feature, from the demo walkthrough)** |
| Owner | AI Product Owner |
| Why now | The #1 issue found in the demo: [first-fix.md](../../first-fix.md) |
| Related | [maintenance reminders](../maintenance-reminders/spec.md): a B2B maintenance reminder without a right leads into this flow |

## 1. Problem
B2B drivers can only use a service (tires, maintenance, wash, …) if their fleet manager has defined a **service right** (`hizmet hakkı`) for them. When no right exists, the app shows a dead-end message: "your fleet manager must define a right". Getting the right happens **offline** (phone, WhatsApp, e-mail):
- The driver doesn't know whether the request was seen, approved or rejected.
- The fleet manager gets unstructured requests (which vehicle? which service? why?) with no history.
- OtoGPT loses the service, or gets it days later. A safety-related service (tires, maintenance) is delayed.

## 2. Target users
| Segment | Role in the flow | v1? |
|---|---|---|
| **B2B fleet driver** | Requests a right for a vehicle + service | ✅ |
| **Fleet manager** | Approves or rejects, sets the quantity and period | ✅ (panel + notifications) |
| OtoGPT ops | Sees request volumes and SLA per company | ✅ (admin, read-only report) |
| B2C users | Not affected (they pay directly) | ❌ |

## 3. Goals and non-goals
**Goals**
1. A driver can request a missing right **in under 30 seconds**, from the exact screen where they hit the dead end.
2. A fleet manager can decide **in one click**, with all the context (driver, plate, service, reason, remaining budget/rights).
3. Both sides see the **status**; on approval the driver continues to the service without searching again.

**Non-goals (v1)**
- Automatic approval rules (e.g. "auto-approve 1 wash/month"). They come in v2, after we see real request patterns.
- Budget/price negotiation, multi-level approval chains.
- Requests for services the company does not have at all in its contract (shown as "not available for your company").

## 4. v1 scope

### 4.1 Driver (mobile)
| Step | Behaviour |
|---|---|
| Dead-end screen → **"Request a right"** (`Hak talep et`) | Replaces the current text-only message on the Tire / Maintenance (and all other service) screens |
| Request sheet | Pre-filled: vehicle (plate), service category. Optional: reason (max 200 chars; quick picks: `Periyodik bakım zamanı`, `Lastik aşınmış`, `Arıza`, `Mevsim değişimi`), urgency (normal / urgent) |
| After sending | Status card on the service screen and in **My requests** (`Taleplerim`): pending → approved / rejected (with the manager's note) |
| Decision push | "Your tire right is approved, create your request now" → deep link to the existing create-request flow, pre-filled |
| Limits | One open request per vehicle + service; cancel possible while pending |

### 4.2 Fleet manager (panel + notifications)
| Step | Behaviour |
|---|---|
| Notification | E-mail + panel badge (push too if the manager uses the app). Contains a **one-click secure link** to the request (signed, single-use, expires in 72 h, requires login) |
| Request detail | Driver, plate (the company's own data), service, reason, urgency, the vehicle's last services and remaining rights |
| Decide | **Approve** (quantity, default 1; period, default this month) or **Reject** (reason required, shown to the driver) |
| Pending list | Sorted by urgency and age; bulk approve |
| Reminder | Pending > 24 h → reminder to the manager; > 72 h → summary to the company's backup approver (if set). Sent by **n8n** (see §4.4) |

### 4.3 Backend (.NET API)
- New aggregate `ServiceRightRequest` (id, companyId, driverId, vehicleId, serviceCategory, reason, urgency, status, decidedBy, decidedAt, decisionNote, grantedRightId).
- On approval, the **same transaction** creates the `ServiceRight` through the existing rights logic, and the request links to it.
- Commands: `CreateServiceRightRequest`, `CancelServiceRightRequest`, `ApproveServiceRightRequest`, `RejectServiceRightRequest`. Queries: `GetMyRightRequests`, `GetCompanyPendingRightRequests`.
- Authorization: drivers see only their own requests; managers only their company's; ops is read-only.
- Domain events → outbox → **webhook to n8n** (`service_right_request.created|decided`), signed with HMAC.

### 4.4 Automation (n8n)
n8n handles the **notification and escalation** side, not the business logic. It never reads Supabase directly; it calls the .NET API.
- `created` → e-mail to the fleet manager with the one-click link (+ Slack/Teams if the company connected one).
- Scheduled every hour: `GET /v1/admin/right-requests?status=pending&olderThan=24h` → reminder; > 72 h → escalation.
- `decided` → nothing (the API sends the push itself; it keeps user-facing pushes in one place).

## 5. Later (v2+)
1. **Auto-approval policies** per company (e.g. "tires: auto-approve if the last tire service was > 6 months ago").
2. **AI assistant**: a driver says "my tires are worn, I need a change" in the chat, and the assistant files the request (a tool call to the API, confirmed by the user).
3. **Maintenance reminders → request**: a due B2B reminder offers "Request a right" directly.
4. Manager **WhatsApp Business** approval buttons.
5. Request analytics for the company: the most requested services, approval times, cost forecast.

## 6. Acceptance criteria (v1)
- **AC-1** Given a B2B driver with no right for "tire" on vehicle `34 TST 001`, when they open the tire service and tap *Create request*, then they see a **Request a right** action instead of a dead end.
- **AC-2** When the driver submits the request sheet, then a request is created with the vehicle and service pre-filled, status `pending`, and the driver sees it in *My requests*.
- **AC-3** Given an open request for the same vehicle + service, when the driver tries again, then they see the existing request (no duplicate).
- **AC-4** When a request is created, then the company's fleet manager(s) receive an e-mail within 2 minutes with a signed link that opens the request after login; the link expires after 72 h or one use.
- **AC-5** When the manager approves with quantity 1 for this month, then a service right is created in the same transaction, the request becomes `approved`, and the driver gets a push that opens the create-request flow pre-filled.
- **AC-6** When the manager rejects, then a reason is required and shown to the driver; no right is created.
- **AC-7** A driver cannot see other drivers' requests; a manager cannot see or decide other companies' requests. An integration test proves 404 for both.
- **AC-8** Given a request pending for more than 24 h, then the manager gets one reminder; after 72 h the backup approver gets one escalation (idempotent: never more than one of each).
- **AC-9** The mobile app and panel use only the .NET API (no Supabase data access); n8n uses only the API and signed webhooks.
- **AC-10** Logs, e-mails to ops and n8n executions contain no driver phone numbers; plates appear only to the driver's own company.

## 7. Success metrics
| Metric | Definition | Target (8 weeks) |
|---|---|---|
| ⭐ **Dead end → service conversion** | Share of "no right" screen views that lead to a completed service within 7 days | Baseline (today ≈ offline/unknown) → **≥ 40%** |
| Time to decision | Median time from request to approve/reject | **< 4 working hours** |
| Request adoption | Share of new rights created via requests (vs. manually in the panel) | ≥ 50% |
| Approval rate | Approved ÷ decided | Monitored (too low = drivers ask for out-of-policy services: add guidance) |
| 🛑 Guardrail: manager load | Requests per manager per week and the share of reminders sent | No company > 20 pending at any time; reminders < 30% of requests |
| 🛑 Guardrail: driver frustration | Cancelled requests and support tickets about rights | Not increasing |

## 8. Rollout
Feature flag per company. Pilot with 2–3 fleet customers who already complain about the offline process, then everyone, after the time-to-decision target holds for 2 weeks.

## 9. Risks and open questions
| Risk / question | Mitigation / owner |
|---|---|
| Who is the approver in a company? One manager, many, regional? | Model approvers as a list per company; confirm with B2B ops |
| Managers ignore e-mails | One-click link, reminders, escalation; measure time to decision per company |
| Requests become a way to bypass fleet policy | The manager always decides in v1; quotas/period are set by the manager |
| Does the existing rights model support "quantity + period"? | Confirm in the API repo (T01-style discovery task) |
