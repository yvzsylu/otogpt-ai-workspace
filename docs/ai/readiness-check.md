# Readiness check: "clone and start with AI, with no explanation"

The success criterion of this repo, tested for real on 15 Dec 2026:

1. A fresh `git clone` into an empty folder, then `make setup` (creates `.env`, runs doctor; the product repos were not available, so they were skipped).
2. A **brand-new Claude Code session** (headless, read-only tools, no extra context) got only this prompt:
   > You just cloned this repo and nobody explained anything. Without editing any files: 1) in one sentence, what is this repo? 2) list the 3 most important architecture rules. 3) give the plan for task T02 of maintenance reminders: files to create (full paths), the tests to write first, and the ACs covered. 4) Is T02 behind a human gate?

**Result**: the agent described the repo correctly, listed the hard architecture rules, produced a tests-first plan for T02 with the correct paths, ACs (AC-1…AC-4) and edge cases, and noticed on its own that T02 depends on T01's 🧑 gate.

Note: on the first interactive run, Claude Code asks you to **trust the folder**. Until you accept, the project's `permissions.allow` list is ignored. The deny rules and hooks are the safety net either way.

## Raw output
```text
1. **What it is:** This is the AI workspace for OtoGPT, a Turkish car-services app. It holds the handbook AI tools read, specs, API contracts, agents and guardrails. The real code (Flutter, .NET, React) lives in other repos that get cloned into `repos/`.

2. **Top 3 architecture rules** (`AGENTS.md` §2):
   - All business data goes through the .NET API. The mobile app and admin panel never query Supabase directly.
   - Schema changes are made only through EF Core migrations, never through the dashboard or `supabase db push`.
   - Every new endpoint is a MediatR command or query, with a FluentValidation validator and a test.

3. **T02 plan** (domain logic only: entities plus a due-date calculator). `repos/otogpt-api` isn't cloned yet, so these paths follow `docs/architecture/backend-dotnet.md` and still need checking against the real repo.

   **Tests to write first**, in `repos/otogpt-api/tests/OtoGPT.Domain.Tests/MaintenanceReminders/`:
   - `DueCalculatorTests.cs`:
     - AC-1: whichever comes first, the km limit or the date limit, sets the due date
     - AC-2: no km reading means date-only, with an "Update your km" flag
     - AC-3: inspection becomes due 30 days before and overdue the day after
     - AC-4: Europe/Istanbul time zone, with the clock pinned through a fake `TimeProvider`
     - Edge cases: a leap year, the 15 Nov and 1 Apr season boundaries, midnight
   - `KmPerDayEstimatorTests.cs`: no readings; a decreasing km value is rejected
   - `OdometerReadingTests.cs`

   **Files to create**, in `repos/otogpt-api/src/OtoGPT.Domain/MaintenanceReminders/`:
   - `ReminderType.cs`
   - `ReminderStatus.cs`
   - `ReminderRule.cs`
   - `VehicleReminder.cs`
   - `OdometerReading.cs`
   - `DueCalculator.cs`
   - `DueResult.cs`
   - `KmPerDayEstimator.cs`

   **Done when:** AC-1 to AC-4 pass, `DueCalculator` has 100% branch coverage, and nothing uses `DateTime.Now`.

4. **Human gate:** T02 has no gate of its own, but it depends on T01, which does. T01 (confirming the contract and data model) is still `todo` and needs a human to approve it, so T02 can't start until that happens. Like every PR, T02 also needs a human to merge it.
```

Re-run it yourself: `make readiness` (needs Claude Code).
