# Worklog: how this repo was built

The brief asks how the result was reached, so this is the honest log. Times are Türkiye time, 15 Dec 2026.

| Time | What | Tool |
|---|---|---|
| before 15:00 | Prepared the machine (Claude Code, GitHub CLI, Flutter, Docker) and an empty skeleton | Claude Code |
| before 15:00 | Inspected the **public iOS build** of OtoGPT installed on the Mac: the bundle metadata, plugin list and screen/module names. This revealed the Flutter structure (`lib/config, models, repositories, providers, pages, router`), the existing AI chat, the home maintenance card and the push route mapper. No source code; no secret values were read or stored. | Claude Code |
| 15:00–15:20 | Read the brief, decided the repo shape (workspace repo + AGENTS.md as single source), sent questions by e-mail | me + Claude Code |
| 15:20–15:30 | AGENTS.md handbook, product context, per-layer architecture rules | Claude Code (drafted), me (reviewed) |
| 15:30–15:35 | Maintenance reminders: spec, contract-first OpenAPI, task breakdown, test plan | Claude Code (drafted), me (scope decisions) |
| 15:35–15:40 | Orchestration, MCP config, guardrails, plus enforcement: permissions, hooks (tested), CI, PR template, CODEOWNERS | Claude Code |
| 15:40– | App map and first fix from the demo walkthrough | me + Claude Code |

## How I used AI
- **Claude Code** was the primary tool: it drafted the documents and config from my decisions, and I reviewed every file. I made the decisions about scope, priorities, v1/v2 and gates.
- I used the same rules this repo sets: small commits, no secrets (the guard hooks were active on this repo while writing it), and `make check` before every push.
- Demo account credentials never appear in this repo or in prompts.
