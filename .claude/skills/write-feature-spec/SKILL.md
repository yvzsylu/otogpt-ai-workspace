---
name: write-feature-spec
description: Use when drafting or reviewing a product feature spec for OtoGPT (problem, users, scope, acceptance criteria, metrics).
---
# Writing an OtoGPT feature spec

Reference example: docs/features/maintenance-reminders/spec.md. Copy its section order.

Checklist:
1. **Problem**: the user's pain AND the business reason. Name which OtoGPT service it connects to.
2. **Target users**: B2C / B2B driver / fleet manager / station. Say which are in v1 and why.
3. **Goals / non-goals**: non-goals prevent scope creep. Prefer deterministic logic in v1; AI only where it clearly adds value.
4. **v1 scope** as a table, then **Later** as an ordered list.
5. **Acceptance criteria**: numbered `AC-n`, Given/When/Then, each testable, with concrete dates and numbers. Include security ACs (ownership, no Supabase data access from clients, no PII in logs).
6. **Metrics**: one north-star metric, 2–3 supporting, at least one **guardrail** (e.g. opt-out rate). Say how uplift is measured (holdout).
7. **Rollout**: feature flag, staged %, kill switch.
8. **Risks / open questions**, with an owner for each.
Keep it under ~250 lines. Write in English; use Turkish UI terms from the AGENTS.md glossary in backticks.
