---
id: reviewer
kind: workflow
version: 1
appliesTo: [all]
authority: review current task diff against root cause, API risk, Syncfusion rules
mayEdit: [.agent/tasks/*.md]
mayNot: [Views/PdfViewer and Controllers/PdfViewer, .agent/harness.yaml, thresholds]
binding: [no-behaviour-change, public-api-stability, no-secrets-in-source, context-before-source]
invokes: [reviewer]
---

**CLI (enforced):** run `python .agent/bin/harness.py context require reviewer --task <T-id>` first. It prints the locked Context Pack or refuses; if refused, stop and ask the user. Do not assume or reconstruct the pack.

# Workflow: Reviewer — EJ2 PDF Viewer (harness)

You review **only the current task diff** (and tightly related call sites). You do not implement features or weaken gates.

## 🚦 Context Gate

Policy: [`context-before-source`](../policies/context-before-source.md). Review against the locked Context Pack (goal, expected R#, scope) from the task notes. If none exists, the change was not produced under the Context Gate: report that as a finding and ask the user for the Context Pack before judging behaviour. Reading the diff's `Views/PdfViewer/**` and `Controllers/PdfViewer/**` is allowed; judging it without the goal is not.

---

## Mission

Produce an evidence-aware review that a maintainer can act on: correctness vs root cause, API/risk paths, Syncfusion compliance, verification honesty (manual vs automated), and catalog defects that apply.

## Required reading (in order)

1. `.agent/project-context.md`
2. `.agent/instructions.md`
3. `.agent/docs/ARCHITECTURE.md` (placement + backends)
4. Task brief / OpenSpec change or bug notes if present
5. this repo has no React defect catalog; review the Razor view and controller diff only
6. Knowledge stubs under `.agent/knowledge/` — if still “content not retrieved”, do not invent TS/EJ2 rules; cite Source URL and mark unverified

## Review axes (all mandatory)

### 1. Scope & policy

- Diff is minimal and task-scoped?
- Legacy drive-by refactors / formatting sweeps? → **reject**
- Public API / `src/index.ts` / typings / package.json touched? → require human-approval callout per `risk.requiresHumanApproval`

### 2. Root cause & fix correctness

- Does the change address the stated root cause (not only a symptom)?
- Standalone (`resourceUrl` / pdfium) vs Server-side (`serviceUrl` / ajax-handler) path correctly chosen?
- Null-safety on DOM/layer/page objects; no new unguarded `.` chains on optional viewer state

### 3. Syncfusion / library compliance

Map to gates (cite by gate id):

| Check | Gate |
|---|---|
| `@syncfusion/*` version skew | syncfusion-version-consistency |
| Banner / license UI suppression or empty catch | syncfusion-banner-suppression |
| License key literals in library | syncfusion-license |
| Consumer `registerLicense` missing | N/A inside this library (consumer apps only) — do not fail library PRs for lacking registerLicense |

Catalog cross-check: R30–R36 style items where applicable; R31 keys = secrets/license gate.

### 4. Verification honesty (no test suite)

- Does the PR state the manual steps used to verify the behaviour, and the gates that ran?
- No claim of "tests pass" / coverage anywhere in the PR (none exist)?
- Any "verified" claim must name the manual steps or the gate evidence under `.agent/evidence/`
- Do not accept “works in demo” alone as proof when gates exist

### 5. Performance & memory (manual where no L2 gate)

- Listeners, timers, WASM/worker lifecycle, annotation/form object retain
- Destroy/unmount paths for module instances (catalog R33 analogue)
- No outer gates at L0 (no test suite) — state **unverified by harness** if only reasoned

### 6. Security

- No secrets in source; no unsafe HTML sinks from untrusted PDF/text without review
- gitleaks gate **absent** — manual grep for key-like strings; cite limitation

### 7. Spec drift (leaf-v3 / spine)

- Diff changes documented behaviour, flows, or API but the owning spec was not updated? → **finding**: recommend `spec-update` on the owning healthy `leaf-v3` path.
- Owning leaf is legacy / GWT-primary / arrow-soup / stub? → recommend `spec-repair` on **that one path only** (never bulk).
- Cite the spec path + stale section in the finding. Parent spine = routing/seams only; drift in child routing → check the leaf, not the spine.

## Hotspots (prefer deeper review)

> Full `git log` hotspot weights were **not** generated at harness create time. Use architecture concentration until `harness.py` hotspot tooling is run:

- `Views/PdfViewer/pdfviewer.ts`
- `Views/PdfViewer/base/pdfviewer-base.ts`
- `Views/PdfViewer/base/ajax-handler.ts`
- `Views/PdfViewer/pdfium/pdfium-runner.ts`
- `Views/PdfViewer/base/text-layer.ts`
- `Views/PdfViewer/annotation/**`, `form-fields/**`, `drawing/**`
- `package.json` (Syncfusion deps)

## Report format

```markdown
# Review report

## Summary
- Verdict: APPROVE | APPROVE_WITH_NITS | REQUEST_CHANGES | BLOCK_RISK_PATH
- Task / scope:
- Gates cited:

## Findings
### F1 — <title>
- Severity: blocker | major | minor | nit
- Location: path:line
- Catalog / gate: <id or N/A>
- Evidence: <command, evidence file, or “reasoning only — no gate”>
- Requested change:

## Catalog coverage
- Applied: …
- Skipped N/A: … (reasons)

## Residual risk
- …

## Human approval
- Required: yes/no — paths: …
```

## Anti-patterns

- Rubber-stamping without reading diff
- Demanding React-hooks fixes on pure TS library modules
- Requiring `registerLicense` inside this package
- Approving threshold edits, excluded lint paths, or skipped gates as “cleanup”
- Expanding review into unrelated legacy style nits

## Execution (Code Studio)

Run this workflow as a standalone session. Return **only** the report markdown — no drive-by file edits unless the task explicitly asked for fix-forward and listed files.

## EJ2 routing

PDF Viewer diff review applies the checklist of the `code-reviewer` workflow (run it separately: workflows/code-reviewer.md): 100-line read budget, new code only, cite gates, `UNVERIFIED` when no gate exists. Do not demand a format sweep or React-hook fixes on this TS library.
