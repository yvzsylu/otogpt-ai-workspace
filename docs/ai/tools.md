# AI tools and connections (MCP)

## Tool choice
| Tool | Used for | Why |
|---|---|---|
| **Claude Code** (primary) | Multi-step tasks across repos: agents, skills, hooks, MCP | Strongest agentic workflow; project config (`.claude/`, `.mcp.json`) is versioned in this repo |
| Cursor / VS Code Copilot | In-editor edits, quick fixes | Read the same `AGENTS.md`; MCP config in `.vscode/mcp.json` |
| Claude Code GitHub Action (optional) | A second automated review on PRs | Runs the same reviewer rules in CI; a human still merges |
| OpenRouter | **In-product** LLM features (the assistant), not dev tooling | Already in the stack; one key, many models, server-side only |

Any tool that reads `AGENTS.md` works. Nothing in the workflow depends on one vendor.

## MCP servers (`.mcp.json`)
All credentials come from env vars (`${VAR}`) or OAuth in the browser. **No secrets are committed.**

| Server | What the agent uses it for | Scope / safety | Auth |
|---|---|---|---|
| **github** | Read issues and PRs, open PRs, read CI logs | Fine-grained PAT, limited to OtoGPT repos: contents read, pull requests + issues read/write. **No admin, no merge** (branch protection) | `GITHUB_PAT` |
| **supabase** | Read the **dev** schema, check data shape, read logs, Supabase docs | `read_only=true`, `project_ref` = **dev** project. Never production | OAuth (browser) |
| **sentry** | Read errors and stack traces for a release or issue | Read issues only | OAuth (browser) |
| **sonarqube** | Read the quality gate and issues for a PR | Read-only token | `SONARQUBE_TOKEN`, `SONARQUBE_ORG` |
| **dart** | Flutter/Dart analysis, pub.dev search, running tests, widget inspection | Local process | none |
| **context7** | Up-to-date library docs (.NET, EF Core, MediatR, Riverpod, go_router, React 19) to avoid hallucinated APIs | Public docs only | none |

### Setup
```bash
cp .env.example .env            # fill in values; .env is git-ignored
make doctor                     # shows which variables are set (never their values)
claude                          # Claude Code asks once to approve the project MCP servers
/mcp                            # inside Claude Code: authenticate the OAuth servers (Supabase, Sentry)
```
VS Code Copilot uses `.vscode/mcp.json` (same servers). Cursor: copy `.mcp.json` to `.cursor/mcp.json`.

## Not connected on purpose
| Not connected | Why |
|---|---|
| Production Supabase or database | Live personal data; humans only, through CI/CD |
| Firebase / FCM send access | An agent must never be able to push to real users |
| SMS provider (approval/reminder SMS) | Same reason: agents never get send access; only the API uses it through `ISmsSender`, and tests use a fake sender |
| App Store Connect / Play Console | Releases are human-gated |
| OpenRouter key in dev tools | It is a product secret that belongs to the API's secret store |
