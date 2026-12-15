# ADR 0004: A compiling .NET sandbox inside the workspace

**Status**: Accepted · 2026-12-15

## Context
Without access to the product repos, agents can only plan; they cannot prove anything with code and tests. Written conventions are also easier to follow when there is a working example.

## Decision
Keep `sandbox/otogpt-api`: a minimal .NET 9 solution with Domain / Application / Infrastructure / Api and a test project, built and tested in CI. Pure Domain tasks can run here first, then be ported to `repos/otogpt-api` by a PR.

## Consequences
- ✅ "Clone and start" includes running real tests on day one.
- ✅ An executable reference of the layering rules.
- ⚠️ It must stay small. Only pure, portable code belongs here: no EF Core models that drift from the real schema, no product secrets.
