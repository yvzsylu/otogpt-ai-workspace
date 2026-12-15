#!/usr/bin/env bash
# Verifies the Claude Code guard hooks block what they should and allow the rest.
set -u
cd "$(dirname "$0")/.."
fail=0
expect() { # $1 hook, $2 expected exit, $3 json
  printf '%s' "$3" | ".claude/hooks/$1" 2>/dev/null; code=$?
  if [ "$code" = "$2" ]; then echo "  ✓ $1 → $2: $3"; else echo "  ✗ $1 expected $2 got $code: $3"; fail=1; fi
}
expect guard-bash.sh 2 '{"tool_input":{"command":"supabase db push"}}'
expect guard-bash.sh 2 '{"tool_input":{"command":"dotnet ef database update"}}'
expect guard-bash.sh 2 '{"tool_input":{"command":"git push --force origin main"}}'
expect guard-bash.sh 2 '{"tool_input":{"command":"cat .env"}}'
expect guard-bash.sh 0 '{"tool_input":{"command":"dotnet test"}}'
expect guard-bash.sh 0 '{"tool_input":{"command":"flutter analyze"}}'
expect guard-secrets.sh 2 "{\"tool_input\":{\"content\":\"OPENROUTER_API_KEY=sk-or-v1-$(printf 'a%.0s' {1..30})\"}}"
expect guard-secrets.sh 2 '{"tool_input":{"content":"-----BEGIN RSA PRIVATE KEY-----"}}'
expect guard-secrets.sh 0 '{"tool_input":{"content":"OPENROUTER_API_KEY="}}'
exit $fail
