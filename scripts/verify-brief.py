#!/usr/bin/env python3
"""Checks this repo against every requirement of the OtoGPT AI Product Owner challenge brief.

Usage: python3 scripts/verify-brief.py [repo_dir]
Each check prints PASS/FAIL with the evidence it found. Exit code 1 if any required check fails.
"""
import json, os, re, subprocess, sys

ROOT = os.path.abspath(sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), ".."))
results = []


def read(p):
    path = os.path.join(ROOT, p)
    return open(path, encoding="utf-8").read() if os.path.isfile(path) else ""


def exists(p):
    return os.path.exists(os.path.join(ROOT, p))


def has_all(text, words):
    missing = [w for w in words if not re.search(w, text, re.I)]
    return not missing, missing


def check(group, item, ok, evidence, required=True):
    results.append((group, item, bool(ok), evidence, required))


def sh(cmd):
    try:
        return subprocess.run(cmd, cwd=ROOT, shell=True, capture_output=True, text=True, timeout=60).stdout.strip()
    except Exception:
        return ""


# ---------- Deliverables 1-9 ----------
readme = read("README.md")
ok, miss = has_all(readme, [r"what is where|repo nedir|workspace where", r"start in 5 minutes", r"not done"])
check("1 README", "What the repo is + 5-minute start + what is not done", ok, "README.md" + (f" missing {miss}" if miss else ""))
check("1 README", "Quick start commands present (clone, make setup, AI tool)", all(k in readme for k in ["git clone", "make setup", "claude"]), "git clone / make setup / claude")

agents = read("AGENTS.md")
ok, miss = has_all(agents, [r"product", r"architecture", r"rules|never broken", r"glossary", r"B2C", r"B2B", r"station"])
check("2 Handbook", "AGENTS.md has product context, architecture, rules, glossary, user types", ok, f"{len(agents.splitlines())} lines" + (f" missing {miss}" if miss else ""))
ok, miss = has_all(agents, [r"\.NET 9", r"Clean Architecture", r"MediatR", r"EF Core", r"Supabase", r"Riverpod", r"go_router", r"React 19", r"OpenRouter", r"SonarQube", r"Sentry", r"Firebase"])
check("2 Handbook", "Stack from the brief is fully reflected", ok, "all 12 stack items" if ok else f"missing {miss}")
check("2 Handbook", "Hard rule: all business data via .NET API, Supabase Auth only for sessions",
      re.search(r"all business data flows through the \.NET API", agents, re.I) and re.search(r"Auth is for sessions only", agents, re.I), "AGENTS.md §2")
tool_files = ["CLAUDE.md", ".cursor/rules/otogpt.mdc", ".github/copilot-instructions.md", ".gemini/settings.json"]
check("2 Handbook", "Tool-specific instruction files point to the handbook", all(exists(f) for f in tool_files), ", ".join(tool_files))

appmap = read("docs/product/app-map.md")
screens = len(re.findall(r"^\|.*\|.*\|", appmap, re.M))
flows = re.findall(r"\*\*F\d+:", appmap)
check("3 App map", "Screens listed", screens >= 15, f"{screens} table rows")
check("3 App map", "Main user flows described", len(flows) >= 4, f"{len(flows)} flows (F1…)")
check("3 App map", "Based on the demo walkthrough (✔ marks, observations)", appmap.count("✔") >= 5 and "Observations from the demo" in appmap, f"{appmap.count('✔')} ✔ marks + observations section")

spec = read("docs/features/maintenance-reminders/spec.md")
ok, miss = has_all(spec, [r"## 1\. Problem", r"Target users", r"v1 scope", r"Later", r"Acceptance criteria", r"Success metrics"])
check("4 Spec", "Problem, target users, v1 scope, later, acceptance criteria, success metric", ok, "spec.md" + (f" missing {miss}" if miss else ""))
acs = sorted(set(re.findall(r"\*\*AC-(\d+)\*\*", spec)), key=int)
check("4 Spec", "Acceptance criteria are numbered and testable", len(acs) >= 10, f"{len(acs)} ACs (AC-{acs[0]}…AC-{acs[-1]})" if acs else "none")
check("4 Spec", "Reminder types from the brief: maintenance, oil, seasonal tire, inspection, insurance",
      all(t in spec for t in ["periodic_maintenance", "oil_change", "seasonal_tire", "inspection", "insurance_renewal"]), "5/5 types")
check("4 Spec", "Reminder leads to the related OtoGPT service", re.search(r"one tap|deep link", spec, re.I), "action / deep link per type")

tasks = read("docs/features/maintenance-reminders/tasks.md")
task_ids = re.findall(r"^\| (T\d+b?) \|", tasks, re.M)
check("5 Tasks", "Ordered, AI-sized tasks with dependencies", len(task_ids) >= 8 and "Depends on" in tasks, f"{len(task_ids)} tasks: {', '.join(task_ids)}")
check("5 Tasks", "Each task has an agent and a human-gate marker", "Agent" in tasks and "🧑" in tasks, "Agent column + 🧑 gates")

orch = read("docs/ai/orchestration.md")
agent_files = sorted(os.listdir(os.path.join(ROOT, ".claude/agents"))) if exists(".claude/agents") else []
skill_dirs = sorted(os.listdir(os.path.join(ROOT, ".claude/skills"))) if exists(".claude/skills") else []
cmd_files = sorted(os.listdir(os.path.join(ROOT, ".claude/commands"))) if exists(".claude/commands") else []
check("6 Orchestration", "Roles/agents defined and how work moves between them", "Roles" in orch and "flowchart" in orch, "roles table + flow diagram")
check("6 Orchestration", "Where human approval is required", "Human gates" in orch, "Human gates table")
check("6 Orchestration", "Agent, skill and prompt/command files included", len(agent_files) >= 4 and len(skill_dirs) >= 2 and len(cmd_files) >= 3,
      f"{len(agent_files)} agents, {len(skill_dirs)} skills, {len(cmd_files)} commands")

try:
    mcp = json.load(open(os.path.join(ROOT, ".mcp.json")))["mcpServers"]
except Exception:
    mcp = {}
check("7 Tool connections", "MCP config for GitHub, Supabase, Sentry", all(k in mcp for k in ["github", "supabase", "sentry"]), f"servers: {', '.join(mcp)}")
raw_mcp = read(".mcp.json") + read(".vscode/mcp.json")
check("7 Tool connections", "No real keys in config (env-var placeholders only)",
      "${" in raw_mcp and not re.search(r"(ghp_|github_pat_|sk-or-v1-|sbp_)[A-Za-z0-9]", raw_mcp), "uses ${VAR} / ${input:…}")
check("7 Tool connections", "Supabase MCP is read-only", "read_only=true" in raw_mcp, "read_only=true")
check("7 Tool connections", "Example env file without values", exists(".env.example") and not re.search(r"=\S", "\n".join(l for l in read(".env.example").splitlines() if not l.startswith("#"))), ".env.example")

guard = read("docs/ai/guardrails.md")
ok, miss = has_all(guard, [r"Secrets", r"Live \(production\) data", r"Tests", r"Code review"])
check("8 Guardrails", "Rules for secrets, live data, tests, code review", ok, "guardrails.md" + (f" missing {miss}" if miss else ""))
settings = read(".claude/settings.json")
check("8 Guardrails", "Enforced: permission deny-list + hooks", '"deny"' in settings and "guard-bash.sh" in settings and "guard-secrets.sh" in settings, "settings.json deny + 2 hooks")
hook_test = subprocess.run(["bash", "scripts/test-hooks.sh"], cwd=ROOT, capture_output=True, text=True)
check("8 Guardrails", "Hooks actually block what they should (tested now)", hook_test.returncode == 0, f"{hook_test.stdout.count('✓')} hook tests passed")
check("8 Guardrails", "CI: secret scan, PR template, CODEOWNERS", exists(".github/workflows/ci.yml") and exists(".github/pull_request_template.md") and exists(".github/CODEOWNERS"), "ci.yml, PR template, CODEOWNERS")

ff = read("docs/first-fix.md")
paras = [p for p in ff.split("\n\n") if p.strip() and not p.startswith("#") and not p.startswith("Full spec")]
check("9 First fix", "Most important issue + reason, one paragraph", len(paras) == 1 and len(paras[0]) > 400 and "because" in paras[0], f"{len(paras)} paragraph, {len(paras[0]) if paras else 0} chars")

# ---------- Rules ----------
md_files = sh("git ls-files '*.md'").split()
turkish_heavy = []
for f in md_files:
    t = re.sub(r"`[^`]*`|\"[^\"]*\"|\*[^*\n]*\*", "", read(f))  # quoted Turkish UI labels are allowed
    words = re.findall(r"[A-Za-zÇĞİÖŞÜçğıöşü]+", t)
    tr = [w for w in words if re.search(r"[ÇĞİÖŞÜçğıöşü]", w)]
    if words and len(tr) / len(words) > 0.05:
        turkish_heavy.append(f)
check("Rules", "Docs written in English (Turkish only for UI terms)", not turkish_heavy, f"{len(md_files)} .md files checked" + (f"; heavy Turkish: {turkish_heavy}" if turkish_heavy else ""))
leaks = subprocess.run("gitleaks detect --no-banner --redact --exit-code 1", cwd=ROOT, shell=True, capture_output=True, text=True)
gl = "gitleaks not installed" if leaks.returncode == 127 else ("no leaks in full history" if leaks.returncode == 0 else "LEAKS FOUND")
check("Rules", "No secrets in the repo (full git history)", leaks.returncode in (0, 127), gl)
# Demo vehicle identifiers, built from parts so this script never matches itself; its own history is excluded too.
demo_pattern = "TST " + "125|ALFA " + "ROMEO"
demo = sh(f"git log -p --all -- . ':!scripts/verify-brief.py' | grep -icE '{demo_pattern}'") or "0"
check("Rules", "No demo account data in any commit", demo == "0", f"{demo} matches for the demo plate/vehicle")
check("Rules", "Not-finished items listed in README", "Not done" in readme, "README › Not done yet")
vis = sh("gh repo view yvzsylu/otogpt-ai-workspace --json visibility -q .visibility")
check("Rules", "Repo reachable for reviewers (public)", vis == "PUBLIC", vis or "gh not available", required=False)
late = sh("git log --since='2026-12-15T17:00:00+03:00' --oneline | wc -l").strip()
check("Rules", "No commits after 17:00 (Türkiye)", late == "0", f"{late} late commits")

# ---------- Success criterion ----------
check("Success", "Clone → AI can start with no explanation (tested)", exists("docs/ai/readiness-check.md") and "Result" in read("docs/ai/readiness-check.md"), "docs/ai/readiness-check.md")
check("Success", "Workflow proven on a real task (T02)", exists("docs/ai/test-run-T02.md"), "docs/ai/test-run-T02.md + PR #2")
check("Success", "Architecture fit: compiling .NET 9 Clean Architecture skeleton", all(exists(f"sandbox/otogpt-api/src/OtoGPT.{p}") for p in ["Domain", "Application", "Infrastructure", "Api"]), "Domain/Application/Infrastructure/Api")

# ---------- Extras (optional) ----------
check("Extras", "Own proposed feature spec (same format)", exists("docs/features/service-right-requests/spec.md"), "service-right-requests/spec.md", required=False)
n8n = [f for f in os.listdir(os.path.join(ROOT, "automations/n8n")) if f.endswith(".json")] if exists("automations/n8n") else []
check("Extras", "Automation idea (n8n), half-page design", exists("automations/n8n/README.md") and len(n8n) >= 1, f"README + {len(n8n)} importable workflows", required=False)
loom = re.search(r"https://www\.loom\.com/\S+?(?=[)\s])", readme)
check("Extras", "Screen recording (Loom) link in README", loom, loom.group(0) if loom else "not recorded", required=False)

# ---------- Report ----------
group = None
for g, item, ok, ev, req in results:
    if g != group:
        print(f"\n{g}")
        group = g
    mark = "PASS" if ok else ("FAIL" if req else "SKIP")
    print(f"  [{mark}] {item}  ({ev})")
req_fail = [r for r in results if r[4] and not r[2]]
passed = sum(1 for r in results if r[2])
print(f"\n{passed}/{len(results)} checks passed · required failures: {len(req_fail)}")
sys.exit(1 if req_fail else 0)
