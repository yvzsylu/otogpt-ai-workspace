#!/usr/bin/env bash
# Checks this workspace repo: secrets, JSON validity, markdown links, hooks.
set -u
cd "$(dirname "$0")/.."
fail=0
echo "1/5 Secret scan"
if command -v gitleaks >/dev/null 2>&1; then
  gitleaks detect --no-banner --redact -v >/dev/null 2>&1 && echo "  ✓ gitleaks clean" || { echo "  ✗ gitleaks found secrets"; fail=1; }
else
  # hook scripts and their tests contain the patterns on purpose
  if git ls-files -- . ':!scripts/test-hooks.sh' ':!.claude/hooks/*' ':!scripts/check.sh' | tr '\n' '\0' \
      | xargs -0 grep -EnI 'sk-or-v1-[A-Za-z0-9]{20,}|AIza[0-9A-Za-z_-]{35}|gh[pousr]_[A-Za-z0-9]{30,}|-----BEGIN [A-Z ]*PRIVATE KEY-----' 2>/dev/null; then
    echo "  ✗ possible secret"; fail=1
  else echo "  ✓ no secret patterns (install gitleaks for a full scan)"; fi
fi
echo "2/5 JSON config"
python3 - <<'PY' || fail=1
import json, sys
import glob
for f in [".mcp.json", ".vscode/mcp.json", ".claude/settings.json", ".gemini/settings.json"] + glob.glob("automations/n8n/*.json"):
    json.load(open(f))
print("  ✓ JSON valid")
PY
echo "3/5 Markdown links"
python3 - <<'PY' || fail=1
import os, re, subprocess, sys
files = [f for f in subprocess.check_output(["git", "ls-files", "*.md"]).decode().split() ]
bad = []
for f in files:
    for link in re.findall(r"\]\(([^)#\s]+)(?:#[^)]*)?\)", open(f, encoding="utf-8").read()):
        if re.match(r"^[a-z]+:", link): continue
        if not os.path.exists(os.path.normpath(os.path.join(os.path.dirname(f), link))): bad.append(f"{f} -> {link}")
if bad: print("  ✗ broken links:\n    " + "\n    ".join(bad)); sys.exit(1)
print(f"  ✓ links ok in {len(files)} files")
PY
echo "4/5 Guard hooks"
./scripts/test-hooks.sh >/dev/null && echo "  ✓ hooks behave" || { ./scripts/test-hooks.sh; fail=1; }
echo "5/5 AI eval dataset (dry-run)"
python3 evals/review-triage/run_eval.py --dry-run >/dev/null && echo "  ✓ review-triage eval: dataset, prompt and PII masking valid" || { echo "  ✗ eval dry-run failed"; fail=1; }
[ $fail = 0 ] && echo "All checks passed." || echo "Checks failed."
exit $fail
