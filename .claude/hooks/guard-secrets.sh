#!/usr/bin/env bash
# PreToolUse hook: blocks writing likely secrets into files.
# Input: tool call JSON on stdin. Exit 2 = block.
input="$(cat)"
secret_patterns=(
  'sk-or-v1-[A-Za-z0-9]{20,}'                 # OpenRouter
  'sk-(ant|proj)-[A-Za-z0-9_-]{20,}'          # Anthropic / OpenAI
  'AIza[0-9A-Za-z_-]{35}'                     # Google API key
  'gh[pousr]_[A-Za-z0-9]{30,}'                # GitHub token
  'github_pat_[A-Za-z0-9_]{30,}'
  'sbp_[A-Za-z0-9]{30,}'                      # Supabase access token
  'eyJhbGciOi[A-Za-z0-9_-]{20,}\.[A-Za-z0-9_-]{20,}'   # JWT (e.g. service_role key)
  '-----BEGIN [A-Z ]*PRIVATE KEY-----'
  'postgres(ql)?://[^:"]+:[^@"]{6,}@'         # DB URL with password
  'https://[0-9a-f]{32}@[a-z0-9.]*sentry\.io' # Sentry DSN with key
)
for p in "${secret_patterns[@]}"; do
  if printf '%s' "$input" | grep -Eq -- "$p"; then
    echo "Blocked by .claude/hooks/guard-secrets.sh: content looks like a secret. Use an env var and add its NAME to .env.example. See docs/ai/guardrails.md." >&2
    exit 2
  fi
done
exit 0
