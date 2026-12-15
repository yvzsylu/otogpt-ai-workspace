# ADR 0002: AGENTS.md as the single instruction file for all AI tools

**Status**: Accepted · 2026-12-15

## Context
Developers use different AI tools (Claude Code, Cursor, Copilot, Codex, Gemini). Each has its own instruction file. Copies drift.

## Decision
`AGENTS.md` is the only place with real content. `CLAUDE.md` imports it (`@AGENTS.md`); `.cursor/rules/otogpt.mdc`, `.github/copilot-instructions.md` and `.gemini/settings.json` point to it. No symlinks (they break on Windows checkouts).
Deep knowledge lives in `docs/` and is linked from AGENTS.md, so the always-loaded context stays short.

## Consequences
- ✅ Tool-agnostic; switching or mixing tools costs nothing.
- ⚠️ Tool-specific power features (sub-agents, hooks, skills) exist only for Claude Code. Others follow the same flow manually (orchestration.md, "Using other tools").
