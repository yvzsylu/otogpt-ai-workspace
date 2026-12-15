# Maintenance reminders: test plan

Every acceptance criterion (AC) in [spec.md](spec.md) has at least one automated test. Test data is fake: plate `34 TST 001`, user "Test Kullanıcı".

| AC | Level | Where | Task |
|---|---|---|---|
| AC-1 earlier of km/date wins | Unit | `OtoGPT.Domain.Tests/DueCalculatorTests` | T02 |
| AC-2 no km → date only + prompt | Unit + widget | Domain tests; mobile `reminder_card_test.dart` | T02, T10 |
| AC-3 inspection lead/overdue | Unit | `DueCalculatorTests` | T02 |
| AC-4 Europe/Istanbul, pinned clock | Unit | `DueCalculatorTests` (fake `TimeProvider`) | T02 |
| AC-5 done resets cycle | Handler | `CompleteReminderHandlerTests` | T04 |
| AC-6 snooze | Handler + job | `SnoozeReminderHandlerTests`, `EvaluationJobTests` | T04, T06 |
| AC-7 action opens the right screen | Unit | mobile `notification_route_mapper_test.dart` | T11 |
| AC-8 station service auto-completes | Handler | `ServiceRecordCreatedHandlerTests` | T07 |
| AC-9 grouped push | Job | `EvaluationJobTests` (fake push sender) | T06 |
| AC-10 caps + quiet hours | Job | `NotificationPolicyTests` | T06 |
| AC-11 idempotency | Job + DB | `EvaluationJobIntegrationTests` (run twice → 1 push) | T06 |
| AC-12 respects notification settings | Job | `EvaluationJobTests` | T06 |
| AC-13 cross-user access → 404 | Integration | `RemindersEndpointsTests` (Testcontainers) | T05 |
| AC-14 no Supabase data access in clients | Static check | CI grep rule (see guardrails) | T09 |
| AC-15 no PII in logs/Sentry | Unit | log-scrubber tests; Sentry `beforeSend` test | T05, T09 |
| AC-16 admin rule change audited | Integration + component | API test + admin form test | T05, T08 |

## Manual checks before beta (staging, test accounts only)
1. Set up a vehicle with km and an inspection date 2 days ahead, then verify the push arrives between 10:00 and 20:00 and opens the reminder.
2. Tap the action and verify the map filtered by service category, and the insurance quote form pre-filled.
3. Turn off reminder notifications and verify no push arrives while the card still shows.
4. Flip the kill switch and verify no pushes and a hidden card.
