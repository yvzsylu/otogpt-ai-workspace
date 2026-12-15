#!/usr/bin/env bash
# PreToolUse hook: blocks dangerous or production-touching shell commands.
# Input: tool call JSON on stdin. Exit 2 = block (stderr is shown to the agent).
input="$(cat)"
deny_patterns=(
  'rm -rf /' 'rm -rf ~' 'rm -rf \*'
  'git push (-f|--force)' 'git reset --hard' 'git clean -fdx'
  'dotnet ef database update'
  'supabase db (push|reset)' 'supabase link'
  'DROP (TABLE|DATABASE|SCHEMA)' 'TRUNCATE '
  'firebase deploy' 'fastlane .*(deliver|supply|release)'
  '(prod|production)[^ ]*\.(supabase\.co|otogpt)'
  'cat [^|]*\.env( |$|")' 'printenv' 'env \|'
)
for p in "${deny_patterns[@]}"; do
  if printf '%s' "$input" | grep -Eiq -- "$p"; then
    echo "Blocked by .claude/hooks/guard-bash.sh (pattern: $p). See docs/ai/guardrails.md. Ask a human to run it if it is really needed." >&2
    exit 2
  fi
done
exit 0
