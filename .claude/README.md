# .claude/: Claude Code project config

| Path | What |
|---|---|
| `settings.json` | Permissions (allow / ask / deny) + hooks. Shared and versioned; personal overrides go in `settings.local.json` (git-ignored) and must not loosen deny rules. |
| `hooks/guard-bash.sh` | Blocks destructive and production-touching commands (migrations to shared DBs, `supabase db push`, force push, DROP, reading `.env`). |
| `hooks/guard-secrets.sh` | Blocks writing content that looks like a secret (API keys, JWTs, private keys, DB URLs with passwords). |
| `agents/` | Sub-agents: planner, test-writer, backend-dev, mobile-dev, admin-dev, reviewer. See docs/ai/orchestration.md. |
| `commands/` | `/start-task <id>`, `/review`, `/spec <idea>`, `/release-notes <version>` |
| `skills/` | `write-feature-spec`, `dotnet-cqrs-use-case`, `flutter-feature-slice`, loaded automatically when relevant. |

Test the hooks: `make check` runs `scripts/test-hooks.sh`.
