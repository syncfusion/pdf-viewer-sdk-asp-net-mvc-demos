---
id: gate-integrity
kind: policy
version: 1
appliesTo: [all]
severity: blocking
enforcedBy: [feature, bugfix, refactor, api-change, escalation, harness-verify]
---

# Policy: Gate Integrity

Protects every gate from being adjusted to fit a change set. The gate exists to tell the truth.
Prime directive in [`.agent/AGENTS.md`](../AGENTS.md).

---

## 1. The rule

> **Never weaken, skip, narrow, disable, or delete a test, gate, assertion, budget, baseline, or policy to make a change pass.**

Fix the code, or escalate. No “temporary”, “unrelated”, or “user is waiting” exception.

---

## 2. Forbidden actions

| # | Forbidden | Instead |
|---|---|---|
| 1 | Leave `fit` / `fdescribe` / `xit` / `xdescribe` in committed code | Un-focus or fix; validator before done |
| 2 | Comment out assertions or whole specs | Fix product or mark task blocked |
| 3 | Widen tolerances so comparisons pass | Find why the value moved |
| 4 | Lower coverage-diff threshold in `harness.yaml` to clear a fail | Restore coverage or justify a separate harness task with human park |
| 5 | `--force` on npm/gulp/git hooks | Resolve rejection |
| 6 | `--no-verify` on commit/push | Make hooks pass |
| 7 | `@ts-ignore` / `@ts-expect-error` to hide real errors | Fix types |
| 8 | `as any` solely to silence typecheck | Model the type |
| 9 | Hand-edit `harness.lock.json` | `python .agent/bin/harness.py lock` after deliberate contract change |
| 10 | Edit a policy to remove the rule you violate | Park policy change for a human |
| 11 | Delete/rename/exclude failing tests from collection | Fix the failure |
| 12 | Loosen `expect` to mere `toBeTruthy()` to hide value bugs | Assert the specified value |
| 13 | Swallow exceptions in tests | Let them fail |
| 14 | Mark a check **PASS** because it was unavailable | Record **NOT RUN** |
| 15 | Suppress Syncfusion license banners or strip license checks | Compliance breach — refuse |
| 16 | Claim `task.py done` without evidence under `.agent/evidence/` | Run gates; attach evidence |

Also forbidden: changing fixtures so a wrong expectation becomes “correct” without a justified fixture-fix task.

---

## 3. NOT RUN is never PASS

| Outcome | Meaning |
|---|---|
| **PASS** | Check ran to completion and succeeded |
| **FAIL** | Check ran and failed |
| **NOT RUN** | Did not run (no `node_modules`, missing tool, skipped lane, etc.) |

Doctor WARN for empty outer lane at L1 is not a product PASS. It is an accepted contract caveat.

---

## 4. Evidence

- Only `.agent/evidence/` artifacts count for `requireEvidenceForDone`.
- Do not paste secrets into evidence filenames or chat.
- Re-run inner lane after substantive fix attempts; keep attempts honest in task notes.
