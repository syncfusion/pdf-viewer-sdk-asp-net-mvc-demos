---
id: definition-of-done
kind: checklist
version: 1
appliesTo: [all]
usedBy: [feature, bugfix, refactor, api-change, security, performance, test-backfill, dependency-upgrade, incident]
---

# Definition of Done — @syncfusion/ej2-pdfviewer

Walk **every** line before `python .agent/bin/task.py done <id>`.  
Any unchecked box → not done. NOT RUN ≠ PASS.

---

## A. Scope & fidelity

- [ ] Change matches the task requirement only ([`requirement-fidelity.md`](../policies/requirement-fidelity.md))
- [ ] No drive-by refactors or format sweeps ([`change-scope.md`](../policies/change-scope.md))
- [ ] Public API unchanged unless task was `api-change` and approved path followed
- [ ] Openspec domain updated if behaviour contract changed (when process requires)

---

## B. Tests

- [ ] Behaviour covered by Jasmine specs (new or existing)
- [ ] No remaining `fit` / `fdescribe` / `xit` / `xdescribe` in the change set
- [ ] Failures observed before fix (bugs) or acceptance red before feature impl — or **NOT RUN** honestly blocked
- [ ] Validator / full suite via of-record **`npx karma start`** when deps exist (not `npm test` / `gulp ci-test`)

---

## C. Inner gates (L1)

Run: `python .agent/bin/harness.py gate run --lane inner`  
Evidence: `.agent/evidence/`  
Of-record under the hood: compile ← **`gulp build`**; tests + coverage-diff ← **`npx karma start`** (lcov at `test-report/coverage/lcov.info`, diffLineRate ≥ 0.70).

| Gate id | PASS? | Notes |
|---|---|---|
| typecheck | | |
| harness-verify | | `python .agent/bin/harness.py verify` |
| eslint | | `gulp es-lint-config && gulp es-lint` |
| compile | | `gulp build` |
| syncfusion-version-consistency | | |
| syncfusion-banner-suppression | | |
| syncfusion-license | | |
| tests | | `npx karma start` |
| coverage-diff | | same suite / lcov; ≥ 0.70 |

- [ ] Every applicable gate **PASS** with evidence, **or** task remains open with **NOT RUN**/FAIL recorded (no fake done)
- [ ] No threshold edits to force green ([`gate-integrity.md`](../policies/gate-integrity.md))

---

## D. Product hygiene

- [ ] Minimal diff; new code only for incidental structure
- [ ] Mode-specific notes (Standalone WASM / Server serviceUrl) if relevant
- [ ] No secrets in logs, evidence, or source

---

## E. Close

- [ ] `task.py done` accepted by harness (evidence rules)
- [ ] Follow-ups EMIT as new tasks
- [ ] PROJECT-STATE gate table updated if this run changed measured truth
