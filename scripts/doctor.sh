#!/usr/bin/env bash
# Checks tools and env vars. Never prints secret values.
set -u
cd "$(dirname "$0")/.."
ok()   { printf "  \033[32m✓\033[0m %s\n" "$1"; }
warn() { printf "  \033[33m!\033[0m %s\n" "$1"; }

echo "Tools"
for t in git gh docker node dotnet flutter dart claude; do
  if command -v "$t" >/dev/null 2>&1; then ok "$t"; else warn "$t not found (needed for: $(case $t in
      dotnet) echo 'API tasks';; flutter|dart) echo 'mobile tasks + Dart MCP';; docker) echo 'integration tests + SonarQube MCP';;
      node) echo 'admin tasks + contract mock';; claude) echo 'Claude Code (or use another AGENTS.md-aware tool)';; *) echo 'workflow';; esac))"; fi
done

echo "Environment (.env)"
if [ -f .env ]; then
  set -a; . ./.env; set +a
  for v in OTOGPT_API_REPO OTOGPT_MOBILE_REPO OTOGPT_ADMIN_REPO GITHUB_PAT SUPABASE_DEV_PROJECT_REF SONARQUBE_TOKEN SONARQUBE_ORG; do
    if [ -n "${!v:-}" ]; then ok "$v is set"; else warn "$v is empty"; fi
  done
else
  warn ".env missing: run 'cp .env.example .env' and fill in DEV values"
fi

echo "Product repos"
for r in otogpt-api otogpt-mobile otogpt-admin; do
  if [ -d "repos/$r/.git" ]; then ok "repos/$r"; else warn "repos/$r not cloned (spec/contract/planning tasks still work)"; fi
done
