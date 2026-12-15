# CLAUDE.md

@AGENTS.md

## Claude Code specifics
- Sub-agents: `.claude/agents/` (planner, backend-dev, mobile-dev, admin-dev, test-writer, reviewer).
- Skills: `.claude/skills/` (loaded automatically when relevant).
- Slash commands: `.claude/commands/` (`/start-task`, `/review`, `/spec`, `/release-notes`).
- Permissions and hooks: `.claude/settings.json`. Do not edit it to loosen a rule; ask a human.
- MCP servers: `.mcp.json` (all credentials come from env vars).
