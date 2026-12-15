# AGENTS.md

Single source of truth for every AI agent in this repo (Claude Code, Gemini CLI, Copilot, Cursor, Codex).
`CLAUDE.md`, `GEMINI.md` and `.github/copilot-instructions.md` are symlinks to this file.

## Project
OtoGPT — corporate fleet services super app (wash, tire, maintenance, tracking, insurance).
Users: fleet managers (web/panel) and drivers (mobile app, plate + corporate password login).
Current goal: see docs/PROJECT_BRIEF.md. Task list: docs/TASKS.md.

## Domain glossary
| Term | Meaning |
|---|---|
| Fleet | A corporate customer's set of vehicles |
| Fleet manager | Company admin; defines quotas, monitors vehicles, receives invoices |
| Driver | Employee using a fleet vehicle; logs in with plate + corporate password |
| Plate | Vehicle license plate; primary vehicle identifier |
| Quota | Service rights per vehicle/driver per period (e.g., 2 washes/month) |
| Service | Wash, tire change, periodic maintenance, insurance, tracking |
| Station / Provider | Partner business delivering a service |
| Appointment | Driver booking at a station |
| Service history | Log of completed services per vehicle |
| Driver score | Behavior score from tracking data |

## Stack
TBD after brief. Candidates: Flutter (mobile), Python FastAPI (API), Supabase/PostgreSQL, n8n (automation), Docker.

## How to work
1. Read docs/PROJECT_BRIEF.md and docs/TASKS.md before any change.
2. Work on ONE task at a time; mark it in TASKS.md (todo → doing → done).
3. Plan first: list files to change and the test you will add; wait for approval on big changes.
4. Small commits, Conventional Commits (feat:, fix:, docs:, chore:, test:).
5. Every feature: tests + docs update. Run `make check` (lint + test) before saying "done".
6. Record non-obvious decisions as ADRs in docs/decisions/.

## Rules
- Never commit secrets; config via .env (see .env.example).
- Personal data (plates, driver names, locations) is sensitive (KVKK): no real data in fixtures, mask in logs, never send to LLMs unless required and minimized.
- All names (files, classes, variables, docs) in English.
- If requirements are unclear, stop and write the question to docs/QUESTIONS.md.

## Commands
TBD after brief: make setup | make run | make test | make lint | make check
