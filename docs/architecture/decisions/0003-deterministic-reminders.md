# ADR 0003: Maintenance reminders are rule-based and computed in the .NET API

**Status**: Accepted · 2026-12-15

## Context
Reminders must be correct (a missed inspection costs the user a fine), explainable and testable. The stack has an LLM gateway (OpenRouter), and the brief's architecture rule is that all business data flows through the .NET API.

## Decision
- Due dates are calculated by a **pure, deterministic `DueCalculator`** in the Domain layer, with admin-configurable rules. **No LLM in the critical path.**
- Evaluation and push sending run as an **idempotent background job inside the API host**. Not Supabase Edge Functions or pg_cron, which would bypass the API and its authorization.
- The LLM is used later (v2) where it adds value: the existing assistant explains reminders and answers questions, reading them through the API as a tool.

## Consequences
- ✅ 100% unit-testable, cheap, no hallucination risk, consistent with the architecture rules.
- ⚠️ Less "smart" in v1: default intervals instead of model-specific ones (planned for v2 with the vehicle catalog).
