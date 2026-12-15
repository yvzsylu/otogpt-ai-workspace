#!/usr/bin/env python3
"""Eval for the review-triage prompt used in automations/n8n/review-triage.workflow.json.

  python3 evals/review-triage/run_eval.py --dry-run            # validate the dataset + prompt, no API call (CI)
  OPENROUTER_API_KEY=... python3 evals/review-triage/run_eval.py [--model openai/gpt-4o-mini]

The system prompt is read FROM the n8n workflow file, so the eval always tests the prompt that ships.
PII in case texts is masked with the same rules as the workflow before sending.
Gate: precision of severity=high >= 0.90, recall of severity=high >= 0.90, JSON validity = 100%.
"""
import json, os, re, sys, urllib.request

HERE = os.path.dirname(os.path.abspath(__file__))
WORKFLOW = os.path.join(HERE, "..", "..", "automations", "n8n", "review-triage.workflow.json")
ALLOWED = {"sentiment": {"positive", "neutral", "negative"},
           "category": {"quality", "price", "damage", "wait_time", "app_bug", "other"},
           "severity": {"low", "medium", "high"}}
GATE = {"high_precision": 0.90, "high_recall": 0.90, "json_valid": 1.0}


def system_prompt():
    wf = json.load(open(WORKFLOW, encoding="utf-8"))
    body = next(n for n in wf["nodes"] if n["name"] == "Classify (OpenRouter)")["parameters"]["jsonBody"]
    m = re.search(r"role: 'system', content: '(.+?)' \}", body, re.S)
    if not m:
        sys.exit("Could not find the system prompt in the n8n workflow")
    return m.group(1)


def mask(t):  # same rules as the n8n "Verify + mask PII" node
    t = re.sub(r"\b\d{2}\s?[A-ZÇĞİÖŞÜ]{1,3}\s?\d{2,4}\b", "[PLATE]", t, flags=re.I)
    t = re.sub(r"(\+?90\s?)?0?5\d{2}[\s-]?\d{3}[\s-]?\d{2}[\s-]?\d{2}", "[PHONE]", t)
    return re.sub(r"[\w.+-]+@[\w-]+\.[\w.]+", "[EMAIL]", t)


def load_cases():
    cases = [json.loads(l) for l in open(os.path.join(HERE, "cases.jsonl"), encoding="utf-8") if l.strip()]
    for c in cases:
        for k, allowed in ALLOWED.items():
            assert c["expected"][k] in allowed, f"{c['id']}: bad expected {k}"
    return cases


def classify(prompt, case, model, key):
    payload = {"model": model, "temperature": 0, "response_format": {"type": "json_object"},
               "messages": [{"role": "system", "content": prompt},
                            {"role": "user", "content": json.dumps({"rating": case["rating"],
                             "serviceCategory": case["serviceCategory"], "text": mask(case["text"])}, ensure_ascii=False)}]}
    req = urllib.request.Request("https://openrouter.ai/api/v1/chat/completions", data=json.dumps(payload).encode(),
                                 headers={"Authorization": f"Bearer {key}", "Content-Type": "application/json"})
    with urllib.request.urlopen(req, timeout=60) as r:
        content = json.load(r)["choices"][0]["message"]["content"]
    try:
        out = json.loads(content)
        return out if all(out.get(k) in v for k, v in ALLOWED.items()) else None
    except json.JSONDecodeError:
        return None


def main():
    prompt, cases = system_prompt(), load_cases()
    sev = {s: sum(c["expected"]["severity"] == s for c in cases) for s in ALLOWED["severity"]}
    print(f"prompt: {len(prompt)} chars from the n8n workflow · cases: {len(cases)} · expected severity {sev}")
    leaked = [c["id"] for c in cases if mask(c["text"]) == c["text"] and re.search(r"\d{3}", c["text"])]
    assert not leaked, f"PII masking missed: {leaked}"
    if "--dry-run" in sys.argv:
        print("dry-run OK: dataset valid, prompt found, PII masking applied")
        return 0
    key = os.environ.get("OPENROUTER_API_KEY")
    if not key:
        sys.exit("Set OPENROUTER_API_KEY (dev key) or use --dry-run")
    model = sys.argv[sys.argv.index("--model") + 1] if "--model" in sys.argv else "openai/gpt-4o-mini"
    tp = fp = fn = valid = 0
    for c in cases:
        out = classify(prompt, c, model, key)
        exp_high = c["expected"]["severity"] == "high"
        if out is None:
            print(f"  {c['id']} INVALID JSON"); fn += exp_high; continue
        valid += 1
        got_high = out["severity"] == "high"
        tp += exp_high and got_high; fp += got_high and not exp_high; fn += exp_high and not got_high
        mark = "ok " if out["severity"] == c["expected"]["severity"] else "DIFF"
        print(f"  {c['id']} {mark} expected={c['expected']['severity']:6} got={out['severity']:6} {out['category']}")
    res = {"high_precision": tp / (tp + fp) if tp + fp else 1.0, "high_recall": tp / (tp + fn) if tp + fn else 1.0,
           "json_valid": valid / len(cases)}
    print(f"\nmodel={model} " + " ".join(f"{k}={v:.2f} (gate {GATE[k]})" for k, v in res.items()))
    ok = all(res[k] >= GATE[k] for k in GATE)
    print("GATE PASSED" if ok else "GATE FAILED: do not ship this prompt/model")
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
