#!/usr/bin/env bash
# One-time setup: create .env from the example, clone product repos, run doctor.
set -eu
cd "$(dirname "$0")/.."
[ -f .env ] || { cp .env.example .env; echo "Created .env from .env.example. Fill in DEV values, then re-run 'make setup'."; }
set -a; . ./.env; set +a
clone() { # $1 = folder, $2 = url
  if [ -z "$2" ]; then echo "skip repos/$1 (URL not set in .env)"; return; fi
  if [ -d "repos/$1/.git" ]; then git -C "repos/$1" pull --ff-only; else git clone "$2" "repos/$1"; fi
}
clone otogpt-api    "${OTOGPT_API_REPO:-}"
clone otogpt-mobile "${OTOGPT_MOBILE_REPO:-}"
clone otogpt-admin  "${OTOGPT_ADMIN_REPO:-}"
chmod +x .claude/hooks/*.sh scripts/*.sh
./scripts/doctor.sh
echo
echo "Next: open Claude Code here ('claude'), approve the project MCP servers, then try: /start-task T01"
