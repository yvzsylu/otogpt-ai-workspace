# OtoGPT AI Workspace

The workspace where OtoGPT features go **from idea to production with AI agents**, quickly and safely.
It holds the handbook AI tools read, the product and architecture context, feature specs and contracts, the agent workflow and the guardrails. The first feature ready to build is **maintenance reminders** (bakım hatırlatmaları).

🎥 **3-minute walkthrough (Loom):** https://www.loom.com/share/c7a26de12aaf47f79fa384164ce6f985

> Product code lives in the OtoGPT product repos (Flutter app, .NET API, React admin). `make setup` clones them into `repos/`. Everything here also works without them.

## Start in 5 minutes

```bash
git clone https://github.com/yvzsylu/otogpt-ai-workspace.git && cd otogpt-ai-workspace
make setup        # creates .env from .env.example, clones product repos (if URLs set), runs doctor
claude            # or Cursor / Copilot / Codex: all of them read AGENTS.md
```
Then in Claude Code:
```text
/start-task T01   # confirm the reminders contract against the real API (read-only)
/start-task T02   # first code task: domain + due calculator, tests first
```
Other tools: open `docs/features/maintenance-reminders/tasks.md` and paste the task's "Prompt" line.

✅ **Workflow test run**: task T02 went through tests-first → implement → independent reviewer (CHANGES REQUESTED → fixed → APPROVE) → PR with green CI: [docs/ai/test-run-T02.md](docs/ai/test-run-T02.md), [PR #2](https://github.com/yvzsylu/otogpt-ai-workspace/pull/2).

✅ **Tested**: a fresh clone plus a brand-new AI session, with no explanation, produced a correct tests-first plan for T02. See [docs/ai/readiness-check.md](docs/ai/readiness-check.md) (re-run with `make readiness`). On the first run, accept Claude Code's *trust this folder* prompt.

**Requirements**: git, GitHub CLI. Per task: .NET 9 SDK + Docker (API), Flutter (mobile), Node 22 (admin). Check with `make doctor`.

## What is where

| # | Brief deliverable | File |
|---|---|---|
| 1 | README | this file |
| 2 | Project handbook for AI tools | [AGENTS.md](AGENTS.md) (single source) + pointers: [CLAUDE.md](CLAUDE.md), [.cursor/rules](.cursor/rules/otogpt.mdc), [.github/copilot-instructions.md](.github/copilot-instructions.md), [.gemini](.gemini/settings.json) · context: [docs/product](docs/product/context.md), [docs/architecture](docs/architecture/overview.md) |
| 3 | App map | [docs/product/app-map.md](docs/product/app-map.md) |
| 4 | Feature spec | [docs/features/maintenance-reminders/spec.md](docs/features/maintenance-reminders/spec.md) + [API contract](contracts/maintenance-reminders.openapi.yaml) + [test plan](docs/features/maintenance-reminders/test-plan.md) |
| 5 | Task breakdown | [docs/features/maintenance-reminders/tasks.md](docs/features/maintenance-reminders/tasks.md) |
| 6 | Orchestration | [docs/ai/orchestration.md](docs/ai/orchestration.md) · agents [.claude/agents](.claude/agents/) · skills [.claude/skills](.claude/skills/) · commands [.claude/commands](.claude/commands/) |
| 7 | Tool connections (MCP) | [docs/ai/tools.md](docs/ai/tools.md) · [.mcp.json](.mcp.json) · [.vscode/mcp.json](.vscode/mcp.json) · [.env.example](.env.example) |
| 8 | Guardrails | [docs/ai/guardrails.md](docs/ai/guardrails.md) · enforced by [.claude/settings.json](.claude/settings.json), [hooks](.claude/hooks/), [CI](.github/workflows/ci.yml), [PR template](.github/pull_request_template.md), [CODEOWNERS](.github/CODEOWNERS) |
| 9 | The first thing I would fix | [docs/first-fix.md](docs/first-fix.md) |
| – | AI in the product: where, how (tools via the API), cost, safety, evals | [docs/product/ai-strategy.md](docs/product/ai-strategy.md) |
| – | **AI eval**: 20 labelled cases + runner + release gate for the triage prompt | [evals/review-triage/](evals/review-triage/README.md) |
| – | Mobile release process (staged rollout, flags, kill switch) | [docs/release/mobile-release.md](docs/release/mobile-release.md) |
| – | Decisions | [docs/architecture/decisions](docs/architecture/decisions/) |
| – | How this repo was built | [docs/worklog.md](docs/worklog.md) |
| Extra | Screen recording: the setup + the proposed feature | [Loom walkthrough](https://www.loom.com/share/c7a26de12aaf47f79fa384164ce6f985) |
| – | **Brief compliance check** (every requirement, automated) | `make verify` → [scripts/verify-brief.py](scripts/verify-brief.py) |
| Extra | Own feature spec: service right requests (from the demo) | [docs/features/service-right-requests/spec.md](docs/features/service-right-requests/spec.md) |
| Extra | Automation (n8n): AI review triage + right-request escalation, **importable workflows** | [automations/n8n/](automations/n8n/README.md) |

## Highlights
- **First fix (from the demo):** a B2B driver without a service right hits a dead end in Tire/Maintenance. The app even says "request it from your fleet manager", but there is no way to do that in the app → [first-fix.md](docs/first-fix.md), solved by the [service right requests](docs/features/service-right-requests/spec.md) spec.
- **Reminders v1 is product-scoped**: B2C first, B2B behind a flag; 5 reminder types; anti-spam policy; a north-star metric measured as uplift against a 10% holdout.
- **Contract-first**: the OpenAPI file lets mobile, admin and API work in parallel from day one (`make mock`).
- **Approval without forcing an app**: the fleet manager can approve right requests from the panel, an e-mail link, or by **replying to an SMS**, chosen per company. The agent must ask before picking a channel (task R05b).
- **n8n**: an importable AI workflow that triages reviews/support with PII masking, validated JSON and a human in the loop.

## Layout

```text
AGENTS.md                      handbook: product, architecture rules, task loop, guardrails, glossary
CLAUDE.md                      @AGENTS.md + Claude Code specifics
contracts/                     OpenAPI contracts, written before code
docs/product/                  context, app map
docs/architecture/             overview + .NET / Flutter / React rules + ADRs
docs/features/<feature>/       spec.md · tasks.md · test-plan.md
docs/ai/                       orchestration · tools (MCP) · guardrails
.claude/                       agents · skills · commands · settings.json (permissions) · hooks
.mcp.json, .vscode/mcp.json    MCP servers (GitHub, Supabase read-only dev, Sentry, SonarQube, Dart, Context7)
evals/                         AI eval sets + runners (gate before a prompt/model ships)
automations/n8n/               importable n8n workflows (AI review triage, right-request escalation)
scripts/, Makefile             setup · doctor · check (secret scan, links, hook tests)
templates/product-repo/        AGENTS.md pointer + architecture-guard CI to copy into product repos
sandbox/otogpt-api/            compiling .NET 9 Clean Architecture skeleton (CI builds + tests it)
repos/                         product repos are cloned here (git-ignored)
```

## How it works in one picture
**Spec → contract → tasks → (plan → failing tests → implement → independent review) per task → PR → human merge → staged release → metrics.**
Humans approve the spec, the contract, migrations, anything that messages real users, every merge and every rollout step. Details: [orchestration](docs/ai/orchestration.md).

## Key decisions
- **One handbook for every AI tool** (`AGENTS.md`), so there is no vendor lock-in ([ADR 0002](docs/architecture/decisions/0002-agents-md-single-source.md)).
- **A workspace repo next to the product repos**, so one place plans cross-repo features ([ADR 0001](docs/architecture/decisions/0001-ai-workspace-repo.md)).
- **Reminders are deterministic and computed in the .NET API.** No LLM in the critical path; the AI assistant explains reminders in v2 ([ADR 0003](docs/architecture/decisions/0003-deterministic-reminders.md)).
- **Guardrails are enforced, not only written down**: permission deny-lists, pre-tool hooks, secret scanning in CI, CODEOWNERS and human gates.

## Not done yet / next steps
- Product repo folder names in `docs/architecture/backend-dotnet.md` and `admin-react.md` are **assumed** standard structures. Task T01 verifies them against the real repos. (The Flutter structure was observed in the live build.)
- The CODEOWNERS teams are placeholders.
- The product repos still need the pointer `AGENTS.md` and the `architecture-guard` CI. Both are ready in [templates/product-repo/](templates/product-repo/); copying them needs access to those repos.
- SonarQube quality gate and Sentry wiring are described (guardrails §4, tools.md) but not configured, because this repo has no product code to scan.
- The n8n workflows were built against n8n's export format but not run against a live API (the internal endpoints are tasks R07 and a backend task in the n8n README).
- Open questions for the backend team are listed in spec §9 (stored km, job scheduler, İYS classification).
