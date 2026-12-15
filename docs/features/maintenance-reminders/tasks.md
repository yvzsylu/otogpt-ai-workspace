# Maintenance reminders: task breakdown

Ordered, AI-sized tasks. Each task is one branch and one PR, completable by one agent in one session.
How to run a task: `/start-task <ID>` in Claude Code, or paste the "Prompt" line into any AI tool.

**Legend.** Agent = the role in [orchestration](../../ai/orchestration.md) · 🧑 = human gate (a human approves the plan or output before the next step) · Repo: `api` / `mobile` / `admin` / `workspace`

| ID | Task | Repo | Agent | Depends on | Gate | Status |
|---|---|---|---|---|---|---|
| T01 | Confirm the contract and data model against the real API | workspace + api (read) | planner | – | 🧑 | todo |
| T02 | Domain: reminder entities + due calculator (pure) | api (or `sandbox/otogpt-api`) | backend-dev | T01 | – | **done in sandbox** (PR: feat/maint-rem-T02-due-calculator); port to api + `VehicleReminder`/lead-km → T02b |
| T02b | `VehicleReminder` entity, `LeadKm`, port sandbox code to api; reviewer minors (km-only without service km, tz fallback test) | api | backend-dev | T02 | – | todo |
| T03 | Persistence: EF Core configuration + migration | api | backend-dev | T02 | 🧑 migration | todo |
| T04 | Application: commands and queries + validators + auth | api | backend-dev | T03 | – | todo |
| T05 | API endpoints + contract and integration tests | api | backend-dev | T04 | – | todo |
| T06 | Evaluation job + push dispatch (caps, quiet hours, idempotency) | api | backend-dev | T05 | 🧑 | todo |
| T07 | Station service record → auto-complete reminder | api | backend-dev | T05 | – | todo |
| T08 | Admin: reminder rules page | admin | admin-dev | T05 | – | todo |
| T09 | Mobile: models, repository, providers | mobile | mobile-dev | T05 | – | todo |
| T10 | Mobile: home card + reminders list + setup sheet | mobile | mobile-dev | T09 | 🧑 UX review | todo |
| T11 | Mobile: push → route mapping + service deep links | mobile | mobile-dev | T10 | – | todo |
| T12 | Analytics events + metrics dashboard query | api + mobile | backend-dev / mobile-dev | T06, T11 | – | todo |
| T13 | Feature flag, holdout and release | all | release (human-led) | all | 🧑 release | todo |

T02–T07 (backend) and T08 (admin) can run **in parallel** with T09–T11 (mobile) once T05's contract is merged, because mobile can work against a mocked API generated from the OpenAPI file.

---

## T01: Confirm the contract and data model against the real API 🧑
- **Goal**: make `contracts/maintenance-reminders.openapi.yaml` and §4 of the spec true to the real codebase.
- **Inputs**: [spec.md](spec.md), the contract, `repos/otogpt-api` (read only), Supabase **dev** schema via MCP (read only).
- **Do**: find the existing `Vehicle` (it already has `Kilometre`, `Şasi No`, `Araç sınıfı` in the app), `ServiceRight`, maintenance request, `ServiceRecord`, `InsurancePolicy` and notification-device entities, and how background jobs and FCM are done today. Adjust the contract and the "Data model" section below. List any gaps as questions.
- **Output**: a PR to the workspace with the contract and data-model diff, plus `docs/features/maintenance-reminders/t01-findings.md`.
- **Acceptance**: every field in the contract maps to an existing column or a planned new one; open questions are listed.
- **Prompt**: `Run T01 from docs/features/maintenance-reminders/tasks.md. Read-only on repos/otogpt-api. Do not write code.`

## T02: Domain: entities + due calculator
- **Goal**: pure domain logic for reminders with no I/O.
- **Do**: in `OtoGPT.Domain`, add `ReminderType`, `ReminderStatus`, `ReminderRule` (value object: interval km/months, lead times, season window), `VehicleReminder`, `OdometerReading`, and a `DueCalculator` that returns `{ dueDate, dueKm, status, trigger: Km|Date|Season }` for a given `now`. Add a km-per-day estimator.
- **Tests first** (`OtoGPT.Domain.Tests`): AC-1, AC-2, AC-3, AC-4, plus edge cases: no readings, decreasing km (rejected), a leap year, the season boundaries 15 Nov and 1 Apr, the time zone at midnight.
- **Acceptance**: 100% branch coverage of `DueCalculator`; no `DateTime.Now`.

**Sandbox run (15 Dec 2026)**: `DueCalculator`, `KmPerDayEstimator`, `TurkeyClock` + 28 tests, 100% line/branch coverage of `DueCalculator`. The reviewer agent's first verdict was CHANGES REQUESTED (missing branch tests, older-reading bug, tz fallback); all fixed. **Deferred to T02b**: `VehicleReminder` entity, km-based lead time (`LeadKm`), and porting to `repos/otogpt-api`.

## T03: Persistence: EF Core configuration + migration 🧑
- **Do**: `IEntityTypeConfiguration` for the new entities; tables `vehicle_reminders`, `odometer_readings`, `reminder_rules`, `reminder_notifications` (with a unique index on `idempotency_key`). Seed default rules. One migration: `AddMaintenanceReminders`.
- **Gate**: a human reviews the generated migration SQL (`dotnet ef migrations script`) before merge. **The agent never applies it to a shared database.**
- **Acceptance**: the migration applies cleanly to an empty Testcontainers Postgres and rolls back with `Down()`.

## T04: Application: commands and queries
- **Do**, in `Application/Features/MaintenanceReminders/`:
  - Queries: `GetMyRemindersQuery` (home card: due and overdue, sorted by urgency), `GetVehicleRemindersQuery`.
  - Commands: `UpdateReminderSettingsCommand`, `AddOdometerReadingCommand`, `CompleteReminderCommand`, `SnoozeReminderCommand`, `DisableReminderTypeCommand`.
  - A FluentValidation validator for each. Ownership check: B2C owner or B2B assigned driver.
- **Tests**: handler tests with fakes; AC-5, AC-6; validation errors.

## T05: API endpoints + contract tests
- **Do**: map the endpoints exactly as in the contract; ProblemDetails errors; OpenAPI generation must match `contracts/maintenance-reminders.openapi.yaml`.
- **Tests**: integration tests (WebApplicationFactory + Testcontainers): the happy path for each endpoint; **AC-13 cross-user access returns 404**; 400 on invalid input.
- **Acceptance**: a contract diff check in CI passes (generated OpenAPI vs. the contract file).

## T06: Evaluation job + push dispatch 🧑
- **Do**: a recurring job (hourly) in the API host: recalculate statuses, select reminders that entered a lead stage, apply the notification policy (spec §4.5), group per user, send via the existing FCM sender, and write `reminder_notifications` with the idempotency key `{reminderId}:{cycle}:{stage}:{yyyy-MM-dd}`. Respect the feature flag and the holdout.
- **Tests**: AC-9, AC-10, AC-11, AC-12 with a fake clock and a fake push sender.
- **Gate**: a human reviews the send logic and caps before it is enabled in staging, because this is the one task that can spam real users.

## T07: Service record → auto-complete
- **Do**: when a service record is created for a matching category (service → maintenance/oil; tire → seasonal tire), complete the matching reminder and add an odometer reading if km is present.
- **Tests**: AC-8; no effect on other vehicles or users.

## T08: Admin: reminder rules page
- **Do**: `src/features/reminder-rules/`: a list of rules per type and an edit form (interval km/months, lead days), confirmation before saving; use the generated API client.
- **Tests**: component tests for the form validation and the confirmation step. AC-16.

## T09: Mobile: models, repository, providers
- **Do**: `models/maintenance_reminder.dart`, `models/odometer_reading.dart`; `repositories/maintenance_reminder_repository.dart` (via `ApiService`); `providers/maintenance_reminder_provider.dart` (Riverpod). Follow the existing patterns in `repositories/` and `providers/`.
- **Tests**: JSON round-trip tests using fixtures that match the contract examples (fake data only).

## T10: Mobile: UI 🧑 UX review
- **Do**: the home card inside `pages/home/home_maintenance_content.dart`; `pages/maintenance/reminders_page.dart`; `pages/maintenance/reminder_setup_sheet.dart` (uses `widgets/app_sheet.dart`); Turkish strings in l10n; the loading, error and empty states from `widgets/state_views.dart`.
- **Tests**: widget tests for each state; the "Update your km" prompt (AC-2).
- **Gate**: the product owner reviews screenshots (from fake data) before merge.

## T11: Mobile: push and deep links
- **Do**: map push type `maintenance_reminder` → `/reminders/:id` in `router/notification_route_mapper.dart`; map reminder actions to the existing flows (*Bakım talebi oluştur* with the type pre-selected, the Lastik tab, Sigorta → *Teklif al* with the vehicle).
- **Tests**: route-mapper unit tests for every reminder type (AC-7).

## T12: Analytics
- **Do**: emit the events listed in spec §7 (no PII); write the SQL or BI query for reminder → booking conversion with the holdout comparison, in `docs/features/maintenance-reminders/metrics.sql`.

## T13: Release 🧑
- Human-led, using `/release-notes`. Feature flag at internal → 10% → 50% → 100%; holdout at 10%; store release notes in TR and EN; monitor Sentry and the opt-out guardrail; kill switch tested.

---

## Data model (draft, confirmed in T01)
```text
odometer_readings   id, vehicle_id, km, recorded_at, source(user|service_record|station)
reminder_rules      id, type, interval_km?, interval_months?, lead_days[], lead_km?, season_start?, active, updated_by, updated_at
vehicle_reminders   id, vehicle_id, type, enabled, interval_km_override?, interval_months_override?,
                    last_done_at?, last_done_km?, explicit_due_date?, due_date?, due_km?, status,
                    snoozed_until?, cycle, updated_at
reminder_notifications id, reminder_id, user_id, stage, sent_at, idempotency_key (unique), push_message_id?
```
