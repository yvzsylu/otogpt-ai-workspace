# AI orchestration

How a feature moves from idea to production with AI agents, and **where a human must approve**.

## Principles
1. **Files are the memory, not the chat.** Specs, tasks, contracts and PR descriptions carry state between agents and sessions. A new session must be able to continue from the files alone.
2. **One task = one fresh session = one branch = one PR.** Small context, small diff, easy review.
3. **Separate writer and checker.** The agent that writes code never approves it: a separate reviewer agent checks, then a human decides.
4. **Contract first.** The OpenAPI contract is agreed before backend, mobile and admin work starts, so they can run in parallel.
5. **Humans own irreversible and user-facing decisions**: scope, schema, sending to real users, merges and releases.

## Roles

| Role | Type | Does | Never does | File |
|---|---|---|---|---|
| **Product owner** | Human | Writes/approves the spec, sets priority, approves gates, decides on releases | – | – |
| **planner** | Agent (read-only) | Turns a spec into tasks, runs T01-type discovery, writes a plan per task | Write product code | [.claude/agents/planner.md](../../.claude/agents/planner.md) |
| **test-writer** | Agent | Writes failing tests from the acceptance criteria **before** implementation | Change production code | [.claude/agents/test-writer.md](../../.claude/agents/test-writer.md) |
| **backend-dev** | Agent | Implements .NET tasks (Domain → Application → Infrastructure → API) | Apply migrations to shared DBs | [.claude/agents/backend-dev.md](../../.claude/agents/backend-dev.md) |
| **mobile-dev** | Agent | Implements Flutter tasks following the existing `lib/` structure | Use Supabase for data | [.claude/agents/mobile-dev.md](../../.claude/agents/mobile-dev.md) |
| **admin-dev** | Agent | Implements React admin tasks | Hand-write API clients for new endpoints | [.claude/agents/admin-dev.md](../../.claude/agents/admin-dev.md) |
| **reviewer** | Agent (read-only) | Reviews the diff against AGENTS.md, the spec ACs and the guardrails; reports by severity | Edit code, approve PRs | [.claude/agents/reviewer.md](../../.claude/agents/reviewer.md) |
| **Tech lead / code owner** | Human | Reviews PRs, approves migrations and contract changes, merges | – | `.github/CODEOWNERS` |
| **Release owner** | Human + `/release-notes` | Builds, staged rollout, monitoring, kill switch | – | [.claude/commands/release-notes.md](../../.claude/commands/release-notes.md) |

## Flow

```mermaid
flowchart TD
  I[Feature idea] --> S["/spec → spec.md<br/>(planner + PO)"]
  S --> G1{{🧑 PO approves spec}}
  G1 --> T[planner → tasks.md + contract]
  T --> G2{{🧑 Tech lead approves contract + data model · T01}}
  G2 --> P[["Per task: /start-task Txx"]]
  P --> PL[planner: plan for the task]
  PL --> GATE{Task has 🧑 gate?}
  GATE -- yes --> G3{{🧑 approves plan}} --> TW
  GATE -- no --> TW[test-writer: failing tests from ACs]
  TW --> D[backend-dev / mobile-dev / admin-dev:<br/>implement until tests + checks pass]
  D --> R[reviewer: diff review]
  R -- findings --> D
  R -- clean --> PR[PR with template<br/>CI: build · tests · Sonar · secret scan · contract check]
  PR --> G4{{🧑 Code owner reviews + merges}}
  G4 --> NEXT{More tasks?}
  NEXT -- yes --> P
  NEXT -- no --> REL[Release: flag → 10% → 50% → 100%]
  REL --> G5{{🧑 Release owner: each rollout step}}
  G5 --> M[Measure: spec §7 metrics]
  M --> I
```

## Human gates (where AI stops and waits)

| Gate | Why a human | Evidence the agent must provide |
|---|---|---|
| Spec approval | Scope and priority are product decisions | spec.md with ACs and metrics |
| Contract + data model (T01) | Hard to change once mobile ships | Contract diff + findings + open questions |
| **Database migration** (T03) | Irreversible on shared data | Generated SQL script + `Down()` + test run |
| **Anything that messages real users** (T06) | Spam or wrong pushes damage trust | Policy tests (caps, quiet hours, idempotency) green |
| UX review (T10) | Brand, copy and usability | Screenshots with fake data |
| **Every PR merge** | Accountability | Green CI + reviewer report + PR checklist |
| **Release / rollout steps** (T13) | Production impact | Release notes, Sentry baseline, kill switch tested |
| Any production action | Agents have no production access by design | – |

## Running tasks in parallel
After the contract is merged, backend and mobile tasks can run at the same time. Use one git worktree per agent so they never share a working directory:
```bash
cd repos/otogpt-api    && git worktree add ../../.worktrees/api-T02 -b feat/maint-rem-T02-due-calculator
cd repos/otogpt-mobile && git worktree add ../../.worktrees/mobile-T09 -b feat/maint-rem-T09-data-layer
```
Mobile develops against a mock of the contract (`contracts/README.md`) until the API is deployed to dev.

## Handoff format (end of every task)
The agent finishes with this block in the PR description and in its final message:
```text
Task: T05  |  Status: ready for review
Changed: <files>
Tests: <added/updated>, all green (command + summary)
ACs covered: AC-13, AC-16
Not done / follow-ups: <list or "none">
Questions for humans: <list or "none">
```

## Using other tools
Everything above is plain Markdown, so it works the same in Cursor, Copilot and Codex: they read `AGENTS.md`, and a "role" is the role file pasted as the first message. The Claude Code agents and commands are a convenience, not a lock-in.
