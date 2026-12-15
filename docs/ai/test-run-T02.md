# Test run: task T02 through the full workflow

To prove the workflow, not just describe it, task **T02** (due-date domain logic) was run end to end in `sandbox/otogpt-api` on 15 Dec 2026. Result: **[PR #2](https://github.com/yvzsylu/otogpt-ai-workspace/pull/2)**, **merged into `main` at 16:46** after the human approval.

| Step (orchestration.md) | What happened | Evidence |
|---|---|---|
| Branch | `feat/maint-rem-T02-due-calculator` | PR #2 |
| test-writer: failing tests first | 21 failing tests for AC-1…AC-4, the seasons and edge cases (red for the right reason: `NotImplementedException`) | commit `test(T02)` |
| backend-dev: implement | `DueCalculator`, `KmPerDayEstimator`, `TurkeyClock` → 22/22 green | commit `feat(T02)` |
| reviewer (independent, fresh headless session, read-only) | **CHANGES REQUESTED**: 2 majors (untested branches, missing scope) and 4 minors (incl. a real bug: an older reading hid the service km) | PR #2, Review 1 |
| backend-dev: fix | All fixed or deferred to T02b. 28/28 green; `DueCalculator` **100% line / 100% branch** coverage. The new test also caught a wrong assumption in my own expected value | commit `fix(T02)` |
| reviewer: re-review | **APPROVE FOR HUMAN REVIEW**; minors became task T02b | PR #2, Review 2 |
| CI | secrets ✓ · workspace-checks ✓ · contract ✓ · **sandbox-api (.NET 9 build + tests) ✓** | PR #2 checks |
| 🧑 Human merge | **Approved by the product owner (Yavuz) after reading the PR and the reviews; merged at 16:46 on his explicit instruction** (the agent never merges on its own) | PR #2 merged |

**What this shows**: the separate writer/checker roles caught real defects before a human looked at the code. The handoff block and task status kept everything in files, so another session can continue from T02b.
