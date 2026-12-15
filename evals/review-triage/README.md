# Eval: review & support triage prompt

Tests the prompt that ships in [the n8n workflow](../../automations/n8n/review-triage.workflow.json) (the runner reads the prompt from that file, so there is one source).

| | |
|---|---|
| Dataset | [cases.jsonl](cases.jsonl): 20 fake, Turkish, real-shaped reviews with expected `sentiment`, `category`, `severity` |
| Covers | Positive/neutral noise, price and double charges, vehicle damage, safety (loose wheel nuts), legal threats, app bugs, wait times, **a prompt-injection attempt** (rt-17), **PII in the text** (rt-20, masked before sending) |
| Gate | `severity=high` precision ≥ 0.90 **and** recall ≥ 0.90, JSON validity 100% |
| When | On every change to the prompt or model, and before enabling the workflow in production |

```bash
python3 evals/review-triage/run_eval.py --dry-run                    # CI: dataset + prompt + masking checks, no API call
OPENROUTER_API_KEY=<dev key> python3 evals/review-triage/run_eval.py --model openai/gpt-4o-mini
```

Status: the dataset and the runner are ready; the live run needs an OpenRouter dev key (not available in this challenge), so only `--dry-run` runs in CI. Grow the set to 50+ cases from real (masked) reviews before production.
