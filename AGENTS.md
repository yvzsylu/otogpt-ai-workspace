# AGENTS.md: OtoGPT AI handbook

This is the **single instruction file for every AI coding tool** used on OtoGPT (Claude Code, Cursor, GitHub Copilot, Codex, Gemini CLI).
Tool-specific files (`CLAUDE.md`, `.cursor/rules/`, `.github/copilot-instructions.md`, `.gemini/settings.json`) only point here, so there is one source of truth.

Read this file fully before any task. Then read only the docs linked for the task at hand.

---

## 1. Product in one paragraph

OtoGPT is an automotive super app (App Store + Google Play, real users). It brings car wash, tires, service/maintenance, insurance, roadside assistance, vehicle appraisal (ekspertiz), vehicle inspection (muayene) and car rental into one app. Partner businesses ("stations") deliver the services. An AI assistant already exists in the app (home screen card + chat page).

- **B2C**: individual vehicle owners.
- **B2B**: corporate fleet drivers. They log in with **plate + password** and use service rights (quotas) defined by their company.
- **Stations**: service points. They use a station mode in the same app (PIN, QR scanner, plate payment, appointments).

More: [docs/product/context.md](docs/product/context.md) · AI features: [docs/product/ai-strategy.md](docs/product/ai-strategy.md) · Screens and flows: [docs/product/app-map.md](docs/product/app-map.md)

## 2. Architecture: hard rules

| Layer | Technology |
|---|---|
| Mobile | Flutter, Riverpod, go_router, Firebase Cloud Messaging |
| Backend API | .NET 9, Clean Architecture, CQRS with MediatR, EF Core |
| Database and identity | Supabase (PostgreSQL, Auth, Storage, Edge Functions) |
| Admin panel | React 19 + TypeScript |
| AI (in product) | OpenRouter |
| CI and quality | GitHub Actions, SonarQube Cloud, Sentry |

**Rules that are never broken:**

1. **All business data flows through the .NET API.** Mobile and admin never query Supabase tables, Storage or RPC directly.
2. **Supabase Auth is for sessions only.** The API validates the Supabase JWT, and authorization lives in the API.
3. Schema changes are made **only with EF Core migrations** in the API repo. Never with the Supabase dashboard, SQL editor or `supabase db push`.
4. LLM calls go **server-side only, through OpenRouter**, behind an interface in the API. No model keys in the mobile app or admin panel.
5. Every new endpoint is a MediatR command or query with a FluentValidation validator and a test.

Details: [docs/architecture/overview.md](docs/architecture/overview.md) · Per layer: [backend](docs/architecture/backend-dotnet.md), [mobile](docs/architecture/mobile-flutter.md), [admin](docs/architecture/admin-react.md) · Decisions: [docs/architecture/decisions/](docs/architecture/decisions/)

## 3. Repository layout

This repo is the **AI workspace**. Product code lives in separate repos, which `make setup` clones into `repos/` (git-ignored). Agents work across them from here.

```text
AGENTS.md                 ← you are here (handbook)
contracts/                ← API contracts (OpenAPI), written before code
docs/product/             ← product context, glossary, app map
docs/architecture/        ← stack rules per layer + ADRs
docs/features/<feature>/  ← spec.md, tasks.md, test-plan.md per feature
docs/ai/                  ← orchestration, tools (MCP), guardrails
evals/                    ← AI eval sets; run them on every prompt/model change
docs/release/             ← mobile release process (versioning, staged rollout, kill switches)
automations/n8n/          ← n8n workflows (outside the app; API-only, PII-masked)
sandbox/otogpt-api/       ← compiling .NET 9 Clean Architecture skeleton: run domain tasks + tests without product repo access
.claude/                  ← agents, skills, commands, settings, hooks
repos/otogpt-api|otogpt-mobile|otogpt-admin   ← cloned product code (not committed)
```

## 4. How to work (task loop)

1. **Pick a task** from the feature's `tasks.md`. Features: [docs/features/README.md](docs/features/README.md). Do one task at a time, in order. Respect `depends on`.
2. **Plan**: restate the goal, list the files you will touch, the tests you will add and the risks. If the task is marked 🧑 *human gate*, stop and wait for approval of the plan.
3. **Branch**: `feat/<feature>-<task-id>-<slug>`, e.g. `feat/maint-rem-T03-due-calculator`.
4. **Test first** where the logic is pure (calculators, mappers, validators).
5. **Implement** the smallest change that meets the acceptance criteria. Follow the existing code style of the repo you are in.
6. **Verify** with the repo's checks (`dotnet test`, `flutter analyze && flutter test`, `npm run lint && npm test`). Never claim "done" with failing or skipped checks.
7. **Review**: run the `reviewer` agent or `/review` on your diff, and fix what it finds.
8. **Open a PR** with the template. Tick the AI-usage box. A human merges, never the agent.
9. **Update docs**: the task status in `tasks.md`, plus the spec or contract if behaviour changed.

Who does what, and where humans approve: [docs/ai/orchestration.md](docs/ai/orchestration.md)

## 5. Guardrails (summary)

Full list: [docs/ai/guardrails.md](docs/ai/guardrails.md). The essentials:

- **No secrets anywhere** in code, docs, prompts, logs or commits. Config comes from env vars; see `.env.example`. Do not read `.env` files.
- **No production access.** MCP servers point at **dev/staging** and are **read-only** where possible. Never run migrations, deploys or data changes against production.
- **No real personal data** (plates, names, phone numbers, locations, policy numbers) in fixtures, tests, prompts or screenshots. Use fake data: plate `34 TST 001`, phone `+90 555 000 00 00`.
- **Tests are required** for every behaviour change. Do not delete or weaken a test to make it pass.
- **Ask, don't guess.** If a requirement is unclear, write the question in the PR or the task and stop.

## 6. Domain glossary

UI language is Turkish. Code, docs and commits are in English. Use these names consistently.

| English (code) | Turkish (UI) | Meaning |
|---|---|---|
| Vehicle | Araç | Car of a B2C user or a fleet. Identified by `Plate`. |
| Plate | Plaka | License plate. Turkish format, e.g. `34 ABC 123`. B2B login identifier. |
| Odometer / mileage | Kilometre | Current km of a vehicle. User-reported in v1. |
| Station | İstasyon / Hizmet noktası | Partner business that delivers a service. |
| Service | Hizmet | Wash, tire, maintenance, insurance, assistance, appraisal, inspection, rental. |
| Service right / quota | Hizmet hakkı | B2B: number of services a vehicle/driver may use per period. |
| Service record | Hizmet geçmişi | A completed service on a vehicle. |
| Appointment | Randevu | Booking at a station. |
| Periodic maintenance | Periyodik bakım | Manufacturer service interval (km or months). |
| Oil change | Yağ değişimi | Engine oil + filter interval. |
| Seasonal tire change | Mevsimlik lastik değişimi | Summer ↔ winter tire switch. |
| Vehicle inspection | Araç muayenesi (TÜVTÜRK) | Mandatory periodic inspection. |
| Traffic insurance | Trafik sigortası | Mandatory yearly liability insurance. |
| Motor insurance | Kasko | Optional comprehensive insurance. |
| Reminder | Hatırlatma | A due/overdue item shown in-app and/or pushed. |
| Campaign | Kampanya | Discount/offer from OtoGPT or a station. |
| Gift code | Hediye kodu | Code that grants rights or registers a user. |
| UTTS | UTTS | National vehicle recognition system for fuel (Ulusal Taşıt Tanıma Sistemi). |
| KVKK | KVKK | Turkish personal data protection law (similar to GDPR). |
| İYS | İYS | Turkish registry for consent to commercial e-messages. |

## 7. Commands

| Command | What it does |
|---|---|
| `make setup` | Checks tools, clones the product repos into `repos/` (URLs from `.env`) |
| `make doctor` | Verifies tools and environment, without printing any secret values |
| `make check` | Checks this repo: secret scan, markdown lint, link check |

Claude Code: `/start-task <id>` · `/review` · `/spec <feature idea>` · `/release-notes`. See [.claude/README.md](.claude/README.md).

## 8. Definition of done

- [ ] Acceptance criteria of the task are met and covered by tests
- [ ] Repo checks are green locally and in CI (build, tests, analyzer/lint, SonarQube quality gate)
- [ ] No secrets, no real personal data, no direct Supabase data access from clients
- [ ] Reviewer agent has run, and its findings are fixed or answered
- [ ] `tasks.md` status updated, plus the spec/contract if behaviour changed
- [ ] PR opened with the template, ready for a human to review and merge
