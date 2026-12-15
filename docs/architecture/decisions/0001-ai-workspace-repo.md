# ADR 0001: A separate AI workspace repo next to the product repos

**Status**: Accepted · 2026-12-15

## Context
OtoGPT has three code bases (Flutter mobile, .NET API, React admin) on different stacks. AI instructions, specs, contracts and agent config are shared by all three. Duplicating them in each repo leads to drift.

## Decision
Keep a single **workspace repo** (this one) that holds the handbook (`AGENTS.md`), product docs, feature specs, contracts and the AI tool config. `make setup` clones the product repos into `repos/` (git-ignored), so an agent opened here sees both the rules and the code.

## Consequences
- ✅ One source of truth; cross-repo features (API + mobile + admin) are planned in one place.
- ✅ Planning and contract tasks work even without product code access.
- ⚠️ Each product repo should get a 5-line `AGENTS.md` pointing here, plus its own CI rules (see guardrails §6), so tools opened directly inside a product repo still follow the rules.
- ⚠️ If OtoGPT moves to a monorepo, `repos/*` becomes `apps/*` and nothing else changes.
