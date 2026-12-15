# Worklog: how this repo was built

The brief says the way to the result matters as much as the result, so this is the honest log. Times are Türkiye time, 15 Dec 2026. The full commit history is the detailed record.

| Time | What | Who / tool |
|---|---|---|
| before 15:00 | Prepared the machine (Claude Code, GitHub CLI, Flutter, Docker) and an empty skeleton | me + Claude Code |
| before 15:00 | Inspected the **public iOS build** of OtoGPT installed on the Mac (bundle metadata, plugin list, screen/module names). This revealed the Flutter structure (`lib/config, models, repositories, providers, pages, router`), the existing AI chat, the home maintenance card and the push route mapper. No source code; no secret values were read or stored. | Claude Code |
| 15:15 | Brief received. Decided the repo shape: a workspace repo with `AGENTS.md` as the single source and contract-first specs. Sent questions by e-mail. | me |
| 15:20–15:35 | Handbook, product context, per-layer architecture rules, the maintenance reminders spec, OpenAPI contract, tasks, test plan | Claude Code drafted, I made the scope decisions (B2C first, B2B behind a flag, deterministic v1, holdout metric) |
| 15:30–15:40 | Orchestration, MCP config, guardrails, and their enforcement: permissions, hooks (tested), CI, PR template, CODEOWNERS, ADRs | Claude Code |
| 15:35 | Fixed the first CI failures (contract lint, secret-scan fallback) | Claude Code |
| 15:36–15:45 | **Demo walkthrough on the phone** (the first demo password failed; I asked for a new one). Found the no-right dead end in Tire/Maintenance → chose it as the first fix | me |
| 15:45–15:50 | App map from the screenshots; aligned the reminders spec with the real flows (the maintenance request flow, the existing `Kilometre` field); the first-fix paragraph; the service right requests spec + tasks | me + Claude Code |
| 15:48 | n8n: importable AI review-triage workflow + right-request escalation workflow | Claude Code, my design |
| 15:50 | **Readiness check**: a fresh clone + a new AI session planned T02 correctly with no explanation | Claude Code |
| 15:55–15:58 | Compiling .NET 9 Clean Architecture sandbox + CI job (ADR 0004) | Claude Code |
| 16:10–16:30 | Brief compliance check (`make verify`) on a fresh clone; Loom walkthrough recorded | me + Claude Code |
| 16:40–16:45 | Right requests: approval channels per company (SMS reply/link, e-mail link, delegate), R05b decision gate, R06b SMS task | me (product decision) + Claude Code |
| 16:46 | PR #2 approved and merged by me (human gate) | me |
| 16:33–16:36 | Mobile release process, AI product strategy, review-triage eval set (CI dry-run) | Claude Code drafted, my priorities |
| 15:59–16:04 | **Test task T02** through the full loop: red tests → green → reviewer CHANGES REQUESTED → fixes (100% branch coverage) → reviewer APPROVE → PR #2 with green CI | Claude Code (agents), me (gate) |

## How I used AI
- **Claude Code** was the primary tool. It drafted documents, config and workflows from my decisions; I reviewed them. I made the product decisions: scope, priorities, v1 vs. later, the human gates, and the choice of the first fix from my own demo walkthrough.
- I used the same discipline this repo asks for: small commits, `make check` before every push, CI green, no secrets.
- The demo account credentials never appear in this repo or in prompts. Screenshots are not committed.
