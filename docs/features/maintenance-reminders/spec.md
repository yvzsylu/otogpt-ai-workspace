# Feature spec: Maintenance reminders (Bakım hatırlatmaları)

| | |
|---|---|
| Status | **Draft v1, ready for review** |
| Owner | AI Product Owner |
| Contract | [contracts/maintenance-reminders.openapi.yaml](../../../contracts/maintenance-reminders.openapi.yaml) |
| Tasks | [tasks.md](tasks.md) · Tests: [test-plan.md](test-plan.md) |

## 1. Problem
Car owners forget date- and mileage-based obligations: periodic maintenance, oil change, the seasonal tire switch, the mandatory inspection (muayene) and the traffic insurance renewal. The costs are real: engine wear, voided warranty, **traffic fines for an expired inspection or insurance**, and driving uninsured.

For OtoGPT, car services are infrequent, so users have little reason to open the app between services. Every one of these obligations maps to a service OtoGPT already sells (service, tires, inspection, insurance). A timely reminder is both **useful to the user** and **a direct path to a booking**.

## 2. Target users
| Segment | v1? | Why |
|---|---|---|
| **B2C vehicle owners** | ✅ **Primary** | They own the obligation and the decision, and convert directly to bookings. |
| B2B fleet drivers | ⚠️ Behind a per-company flag, off by default | Using a service needs a **service right** from the fleet manager (seen in the demo). Without a right, a reminder must lead to the [service right request](../service-right-requests/spec.md) flow, not to a dead end. Pilot with 1–2 companies. |
| Fleet managers | ❌ v2 | Need a fleet-level view in the admin/fleet panel (see Later). |
| Stations | ❌ | Not a target of reminders. |

## 3. Goals and non-goals
**Goals**
1. The user is reminded **before** each obligation is due, through the in-app card and a push notification.
2. From a reminder, the user reaches the **matching OtoGPT service in one tap**.
3. Setup takes **under 60 seconds** per vehicle, and sensible defaults work without any setup.

**Non-goals (v1)**
- Exact manufacturer service schedules per make/model/engine.
- Automatic mileage from OBD or telematics.
- LLM-generated reminders. The v1 logic is **deterministic and testable**, with no LLM in the critical path.

## 4. v1 scope

### 4.1 Reminder types
| Type | Trigger | Default rule | Data source in v1 | Lead times | Action (deep link) |
|---|---|---|---|---|---|
| `periodic_maintenance` | km **or** months, whichever comes first | 15,000 km / 12 months | Last service: OtoGPT service record, or user input. Km: the vehicle's `Kilometre` field (see 4.2) | 30 days / 1,000 km before, on the due date, overdue +7 days | Existing **Bakım talebi oluştur** flow, *Periyodik bakım* pre-selected |
| `oil_change` | km or months | 10,000 km / 12 months | Same as above | 14 days / 500 km before, due, overdue +7 days | **Bakım talebi oluştur**, *Yağ ve filtre* pre-selected |
| `seasonal_tire` | Season window | Winter: from 15 Nov · Summer: from 1 Apr | Calendar only. "I already switched" stops it for the season. | Window start, +14 days if not done | Lastik tab: nearby tire shops |
| `inspection` (muayene) | Date | Next inspection date entered by the user | User input (shown in e-Devlet / on the registration) | 30, 7 and 1 days before, overdue +1 day | Inspection service / info screen |
| `insurance_renewal` | Date | Policy end date | Policies added via **Poliçe ekle** (the app already promises "days until expiry") | 30, 7 and 1 days before | Sigorta → **Teklif al**, pre-filled with the vehicle |

Default intervals are **admin-configurable rules**, not hard-coded. Users can override intervals per vehicle ("my manual says 20,000 km").

### 4.2 Mileage in v1
- **The vehicle already has a `Kilometre` field** (Araçlarım), but it is empty ("Kayıtlı değil") for the demo vehicle. For B2B vehicles the value comes from the fleet (read-only for the driver); for B2C the owner enters it. v1 adds odometer readings behind that field, without a second km concept.
- The user enters the **current km** at setup, and when completing a service.
- The API estimates daily km from the last two readings (minimum 7 days apart). Without that, it uses a default of 40 km/day, shown as an *estimate*.
- If the newest reading is older than 60 days, the app shows a **"Update your km"** prompt on the home card, with one tap and a number pad.

### 4.3 Surfaces (mobile)
1. **Home card**: the existing home maintenance area (`pages/home/home_maintenance_content.dart`) shows the most urgent item: title, due text ("in 12 days" / "~800 km"), a primary action and "Done".
2. **Reminders list** per vehicle: all types with status (upcoming / due / overdue / snoozed / done), plus edit settings.
3. **Setup sheet**: the vehicle's current km, last maintenance date/km (optional), inspection date (optional) and a per-type on/off switch. Pre-filled from data we already have.
4. **Push notification**: tapping it opens the reminder detail (route mapping in `router/notification_route_mapper.dart`).

### 4.4 User actions on a reminder
| Action | Effect |
|---|---|
| **Book / Get a quote** | Deep link to the matching service, then the `reminder_action_tapped` event |
| **Done** (`Yaptırdım`) | Asks for the date (+ km for km-based types), resets the cycle and adds an odometer reading |
| **Snooze** | 7 days (km-based: 7 days or +500 km) |
| **Turn off this type** | Per vehicle and type; can be turned back on in settings |

A service completed **at an OtoGPT station** for a matching category auto-completes the reminder (service record → reminder).

### 4.5 Notification policy (anti-spam)
- At most **1 reminder push per user per day** and **3 per week**. Several due items are grouped into one push.
- Sent only between **10:00 and 20:00** Türkiye time.
- No push for a reminder that is snoozed, done or turned off, or whose app notification preference is off (respects the existing notification settings).
- **Consent**: reminder pushes are informational, about the user's own vehicle. They contain **no price, discount or campaign** unless the user has commercial-message consent (İYS). *To be confirmed with legal before launch.*

### 4.6 Status model
```text
upcoming ──(enters lead window)──▶ due ──(passes due date/km)──▶ overdue
    ▲                                │  │                           │
    │                                │  └──snooze──▶ snoozed ───────┤ (wakes up)
    └──────────(done: cycle reset)───┴──────────────────────────────┘
dismissed (type turned off) is terminal until turned on again
```

## 5. Later (v2+, ordered)
1. **Make/model-specific intervals** using the existing vehicle catalog (`vehicle_catalog_repository`).
2. **AI assistant integration**: the in-app assistant answers "When is my next service?" and explains reminders. It reads reminders through the API as a tool; it never invents due dates.
3. **Fleet manager view** (B2B): upcoming and overdue items across the fleet, bulk booking with service rights, and a weekly summary email.
4. **Smart timing**: send at the hour each user usually opens the app; seasonal tire timing by city temperature forecast.
5. **Other channels**: SMS or email for high-stakes items (inspection or insurance overdue), with İYS consent.
6. **Automatic km**: from station check-ins (the station enters km at service) and, later, telematics.

## 6. Acceptance criteria (v1)
Given/When/Then. Every criterion maps to at least one test in [test-plan.md](test-plan.md).

**Calculation**
- **AC-1** Given last maintenance on 2026-01-10 at 50,000 km, a 15,000 km / 12-month rule and an estimated 40 km/day, when due is calculated, then the due date is the **earlier** of 2027-01-10 and the date the estimate reaches 65,000 km, and the reminder states which limit triggered.
- **AC-2** Given no odometer reading, when a km-based reminder is calculated, then it is date-based only and the app shows an "Update your km" prompt.
- **AC-3** Given an inspection date of 2027-03-01, then the reminder becomes `due` on 2027-01-30 (30 days before) and `overdue` on 2027-03-02.
- **AC-4** All date logic uses the Türkiye time zone (Europe/Istanbul), and tests pin the clock.

**Actions**
- **AC-5** When the user taps **Done** with a date and km, then the cycle resets from those values, an odometer reading is stored and no further push is sent for the old cycle.
- **AC-6** When the user snoozes, then no push is sent for 7 days, and the reminder returns to its real status afterwards.
- **AC-7** When the user taps the primary action, then the matching flow opens pre-filled: maintenance/oil → *Bakım talebi oluştur* with the type selected; tire → Lastik tab; insurance → *Teklif al* with the vehicle.
- **AC-8** When a matching service record is created at an OtoGPT station, then the matching reminder is completed automatically.

**Notifications**
- **AC-9** Given 3 reminders become due on the same day, then the user gets **one** grouped push.
- **AC-10** A user never gets more than 1 reminder push per day or 3 per week, and never outside 10:00–20:00 TRT.
- **AC-11** If the background job runs twice, then no duplicate push is sent (idempotency key per reminder, cycle, stage and day).
- **AC-12** Given the user disabled reminder notifications in notification settings, then no reminder push is sent (the in-app card still shows).

**Security and data**
- **AC-13** A user can only read and change reminders of vehicles they own (B2C) or are assigned to (B2B). An integration test proves cross-user access returns 404.
- **AC-14** Mobile and admin access reminders **only via the .NET API**. There are no Supabase table reads in client code.
- **AC-15** Logs and Sentry events contain no plate, km history, location or policy number in plain text.

**Admin**
- **AC-16** An admin can view and change default intervals and lead times per type. Changes are audit-logged and apply at the next evaluation.

## 7. Success metrics
| Metric | Definition | v1 target (first 8 weeks after 100% rollout) |
|---|---|---|
| ⭐ **Reminder → booking conversion** (north star) | Share of reminders that reached `due` and were followed by a booking or purchase of the matching service on OtoGPT within 14 days | Baseline in week 1–2, then **≥ 8%** |
| Setup rate | Share of weekly active B2C users with at least 1 vehicle reminder configured | ≥ 30% |
| Push open rate | Reminder pushes opened ÷ delivered | ≥ 15% |
| On-time rate | Inspection and insurance items done before the due date, for users with reminders | Up vs. a holdout group |
| 🛑 Guardrail: opt-out | Users turning reminder pushes off within 7 days of a reminder push | < 3% |
| 🛑 Guardrail: OS-level push disable / uninstall | Compared with the 4 weeks before launch | No significant increase |

**Experiment design**: a 10% holdout of eligible users gets no reminder pushes (the in-app card stays), so conversion is measured as **uplift**, not as correlation.

**Events** (with no PII in properties): `reminder_setup_completed`, `reminder_became_due`, `reminder_push_sent`, `reminder_push_opened`, `reminder_card_viewed`, `reminder_action_tapped`, `reminder_completed {source: user|station}`, `reminder_snoozed`, `reminder_type_disabled`, `booking_created {from_reminder_id}`.

## 8. Rollout
1. Internal: staff accounts, behind the feature flag `maintenance_reminders`.
2. Beta: 10% of B2C users (excluding the holdout) via a remote flag. Watch Sentry, push volume and opt-outs for 1 week.
3. 50%, then 100%. B2B pilot with 1–2 companies after that.
4. Kill switch: the flag off stops the job from sending, and the home card hides.

## 9. Risks and open questions
| Risk / question | Mitigation / owner |
|---|---|
| Users don't enter km, so km-based reminders are inaccurate | Date fallback, km prompt, km from station check-ins in v2 |
| Push fatigue causes opt-outs | Caps, grouping, quiet hours, the opt-out guardrail metric, kill switch |
| İYS/KVKK: are reminders commercial messages? | Keep them informational with no offers; **legal review before beta** |
| Wrong due date damages trust (e.g. a missed inspection) | Inspection and insurance from explicit user dates only; show "based on your input" |
| Does the API already store vehicle km, the inspection date and the job scheduler? | **Open question to the backend team** (T01 confirms against `repos/otogpt-api`) |
| B2B: reminder without a service right | B2B is off by default in v1; when on, the action becomes "Request a right" ([service right requests](../service-right-requests/spec.md)) |
