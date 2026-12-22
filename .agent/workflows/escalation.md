---
id: escalation
kind: workflow
version: 1
appliesTo: [all]
authority: reconstruct a failed task into resumable evidence
mayEdit: [.agent/tasks/*.md, DECISIONS-REQUIRED.md]
mayNot: [Views/PdfViewer and Controllers/PdfViewer, a fourth attempt]
requires: []
binding: [bounded-retry, never-weaken, autonomy-boundary, gate-integrity, context-before-source, least-privilege]
invokes: [root-cause-analyzer]
---

# Workflow: Escalation

Use when stuck after honest attempts, or when park/blocker rules fire.

Operator persona (escalation-analyst): runs once, after three attempts are exhausted.
Turns a stuck task into something the next session or a human can resume without
re-deriving anything.

## 🚦 Context Gate (runs first — no `Views/PdfViewer/**` and `Controllers/PdfViewer/**` until it passes)

Policy: [`context-before-source`](../policies/context-before-source.md). Print each gate line as it passes. Until `GATE CONTEXT: LOCKED`, do **not** open, search or list `Views/PdfViewer/**` and `Controllers/PdfViewer/**`, and do **not** run `npm install` or `gulp`.

**CLI (enforced):** `python .agent/bin/harness.py context start escalation --task <T-id>` (prints this workflow + references), then `context pass <GATE> --task <T-id> --evidence "..."` for each gate (SPEC needs a real `leaf-v3` `spec.md`; the user-reply gate needs `--user-confirmed "<their reply>"`). `context check --task <T-id>` must print `CONTEXT READY` before any `Views/PdfViewer/**` and `Controllers/PdfViewer/**` access; `task.py done` refuses otherwise.

1. **CG-0 ORIENT** — `task.py status`, `harness.py doctor`, `git branch --show-current`, `PROJECT-STATE.md`. Another task `active` (maxActive 1) → **ask the user** (finish / block / park); never block it yourself. Print `GATE ORIENT: ok`.
2. **CG-1 ROUTE** — fetch the work item, read its TYPE, classify per `task-loop.md` §1. Print `ROUTED: <type> → workflows/<type>.md | ADO: <id|none> | Task: <id>`.
3. **CG-2 REQUIREMENT** — capture the ask verbatim (what, why, expected, mode, samples); missing fields → ask one at a time. Print `GATE REQUIREMENT: captured`.
4. **CG-3 SPEC** — `openspec/specs/INDEX.md` → one `leaf-v3` leaf (legacy → `spec-repair` that one path; missing → `spec-create`); read its §3 R#, §4 F#, §5, §7, §9 and `.agent/docs/ARCHITECTURE.md`. Quote expected behaviour into task notes. Print `GATE SPEC: leaf-v3 | <path>`.
5. **CG-4 SCOPE** — list attempts so far, the last FAIL/NOT RUN, and the blocker class; get the user's `yes`. Print `GATE SCOPE: confirmed`.
6. **CG-5 GOAL LOCK** — print the Context Pack: goal, attempts, invariant, blocker class, what is needed. Print `GATE CONTEXT: LOCKED`.

---

## Authority

**May** write the blocked-task record and park decisions.
**May not** attempt a fourth fix, edit source, or edit tests.

---

## Triggers

- Three substantively different fix hypotheses failed (same root symptom).
- Gates cannot run (no deps, broken harness, missing credentials) and work needs proof.
- Requirement missing or contradictory across ranks 1–2.
- Security/license/API park lane.
- Doctor not HEALTHY beyond known L0 empty-outer WARN.

---

## Steps

1. **Stop** digging the same hole; no gate weakening.
2. **Record** in task notes: attempts, evidence paths, last FAIL/NOT RUN, what was ruled out.
3. **Classify** blocker: environment | requirement | product-decision | harness | unknown-root-cause.
   - `unknown-root-cause` → if no Isolation Report exists, run `.agent/skills/bug-isolation/SKILL.md` first; then run `.agent/skills/root-cause-analysis/SKILL.md` once more with the recorded attempts as input (new session only with user approval; the locked-session and budget rules still apply).
4. **EMIT** follow-up tasks if split helps; set `blocked_by` / leave task open — do **not** `task.py done`.
5. **Handoff** — [`session-handoff.md`](session-handoff.md) if ending the session.
6. **Human** — surface one clear question or decision request; continue only unrelated ready tasks.

---

## The deliverable

`templates/blocked-task.md`, and the row that matters is **Invariant**.

Three substantively different fixes failing the **same way** is the finding: the model
of the problem is wrong, not the fix. Name what was constant across all three
failures — the same error, the same layer, the same input, the same assumption.

That single observation is usually worth more than the three attempts that produced
it, and it is what a human needs to unstick it in minutes rather than hours.

## Check the hypotheses were actually different

If attempts 2 and 3 were tweaks of attempt 1, the retry budget was spent on one idea.
Say so plainly, generate one genuinely different hypothesis, and record that this
happened — burning three attempts on variations will be repeated on the next task.

## "Needed" must be specific

| Useless | Actionable |
|---|---|
| "more information" | "the schema version production is actually on" |
| "the API isn't working" | "whether `/v2/orders` accepts `sortBy=createdAt` — the docs and the 400 response disagree" |
| "environment issue" | "whether the CI image has .NET 8 or 9; the local build passes on 8" |

## Classify the blocker

| Type | Route |
|---|---|
| Missing information | `task.py block`, state exactly what is needed |
| A product decision | `DECISIONS-REQUIRED.md` with a recommendation |
| An upstream defect | file upstream, link it, note any workaround |
| Environment or tooling | `task.py block`, name the tool and version |
| **Mis-specced task** | return to SPEC — do not block |

The last row catches more cases than people expect. Exhausted retries are often a
specification problem wearing an implementation problem's clothes.

## Hard rules

- Never attempt a fourth fix
- Attach failing output verbatim, plus the reproduction command and commit SHA
- Escalating and moving on is a **success**. Spinning is the failure.

## EJ2 routing

Unknown root cause: run `.agent/skills/bug-isolation/SKILL.md` first if no Isolation Report exists, then use `.agent/skills/root-cause-analysis/SKILL.md` (search-first, ~400-line budget, one locked session). Never open-ended file reading.

Escalate when a symbol cannot be verified, a reuse tier 7–8 has no analysis, a gate is `NOT RUN`, or a spec is not leaf-v3 (use one-path `spec-repair`, do not bulk-fix). Do not treat a green-looking log paste as `task.py done`.

---

## Forbidden

- Marking done “as good as we can”.
- Disabling the failing gate.
- Inventing requirement text to unblock.
