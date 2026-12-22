---
id: context-before-source
kind: policy
version: 1
appliesTo: [all]
severity: blocking
enforcedBy: [bugfix, feature, refactor, api-change, performance, security, incident, test-backfill, dependency-upgrade, escalation, implementer, test-case-writer, task-loop]
---

# Policy: Context Before Source (mandatory)

The agent must understand the **complete goal** before it opens any file under `src/**`.
Reading source first produces confident but wrong diagnoses (it reasons from code, not from
the requirement and the specified behaviour). This policy fixes the order for every workflow.

---

## 1. The rule

> **No file under `src/**` may be opened, searched, or listed until the Context Gate (CG-0 … CG-5) has passed and `GATE CONTEXT: LOCKED` has been printed.**

Allowed before the gate: `.agent/**`, `openspec/**`, `package.json`, `.agent/docs/**`, the work
item (ADO / YAML / user text), `git` metadata, and the task index.
Not allowed before the gate: `src/**`, `spec/**` test files, `node_modules/**`, `npm install`,
`gulp *`, `npx karma start`. Environment setup and reproduction run **after** the gate.

A fetched work item is **not** an isolated bug. Having the ADO text does not satisfy CG-4.

---

## 2. The Context Gate (run in order; print each line as it passes)

| Gate | Do | Print |
|---|---|---|
| **CG-0 ORIENT** | `task.py status`, `harness.py doctor`, `git branch --show-current`, read `PROJECT-STATE.md`. If a task is already `active` and it is not this work, **stop and ask the user**: finish it, block it, or park it. Never block, defer or abandon another task on your own. If doctor is not HEALTHY, apply `gate-failure-ask-user`. | `GATE ORIENT: ok \| branch=<b> \| active=<id\|none>` |
| **CG-1 ROUTE** | Classify per `task-loop.md` §1 (fetch the work item and read its TYPE; doubt → ask). | `ROUTED: <type> → workflows/<type>.md \| ADO: <id\|none> \| Task: <id>` |
| **CG-2 REQUIREMENT** | Capture verbatim: symptom/ask, expected, actual, mode (Standalone/Server), samples. Missing fields → ask one at a time. Write the task `## What`. | `GATE REQUIREMENT: captured` |
| **CG-3 SPEC** | `openspec/specs/INDEX.md` → **one** leaf. Shape-check it is `leaf-v3` (legacy → `spec-repair` that one path; missing → `spec-create`). Read §3 R#, §4 F#, §5, §7, §9 of the leaf. Read `.agent/docs/ARCHITECTURE.md` and `PRODUCT.md` as needed. Quote the expected behaviour (R#) into task notes. | `GATE SPEC: leaf-v3 \| <path> \| R#=<ids>` |
| **CG-4 SCOPE / ISOLATE** | Bug types: run `skills/bug-isolation` (chat only, zero source) and get the user's `yes` on the Bug Report. Feature/api-change: freeze acceptance criteria and get the user's `yes`. Other types: list files/areas in scope and the success measure. | `GATE ISOLATION: confirmed` (bug) / `GATE SCOPE: confirmed` (other) |
| **CG-5 GOAL LOCK** | Print the Context Pack: one-line goal, expected behaviour (R#), entry point (§5), flow (F#), scope boundary, out-of-scope, mode. Ask the user to confirm only if any line is uncertain. | `GATE CONTEXT: LOCKED` |

Source work (search, read function bodies, edit) starts **after** `GATE CONTEXT: LOCKED`, and then
follows the routed workflow and its skill budgets (RCA: search-first, ~400 lines, ask at ~300).

### Goal per workflow type

| Workflow | The goal that must be understood before `src/**` |
|---|---|
| bugfix / incident | Observed vs expected, trigger, mode, isolation findings, spec R#/F# |
| feature / api-change | Acceptance criteria, public-API impact, owning leaf, reuse candidates (from spec, not code) |
| refactor | Behaviour to preserve (R#), files in scope, existing tests covering it (named from spec) |
| performance | Metric, baseline, budget, scenario |
| security | Vulnerability class, reachable path claim, severity |
| dependency-upgrade | From/to versions, breaking-change notes from release docs |
| test-backfill | Target ranges and the behaviour they implement (from spec) |
| escalation | Attempts so far, invariant, blocker class |

---

### Applicability by workflow

| Group | Workflows | How the gate applies |
|---|---|---|
| Full gate (CG-0…CG-5) | bugfix, feature, refactor, api-change, performance, security, incident, test-backfill, dependency-upgrade, escalation | Run the gate in the workflow file before any `src/**` read |
| Consumes a locked Context Pack | implementer, test-case-writer, test-case-validator, reviewer, code-reviewer, create-pr | Need the Context Pack from the task notes; if missing, run/request the gate first |
| Never reads source | requirements-analyst, spec-writer, docs-writer, task-planner, release, milestone, project-bootstrap, new-work, session-handoff, task-loop | Produce or hand over the inputs of the gate; any source work becomes a task that runs its own gate |

---

## 3. If the order was broken

If a `src/**` read, `npm install` or build happened before `GATE CONTEXT: LOCKED`:

1. Stop. Say so plainly: which gate was skipped and what was opened.
2. Discard conclusions drawn from that read (they are not evidence).
3. Resume at the first unmet gate. The lines read still count toward the RCA budget.

---

## 4. Forbidden

- Skipping a gate because the cause "looks obvious" or the work item already names a file.
- Treating the work item text as the Bug Report or as isolation.
- Blocking, deferring or deleting another active task to free the lane without asking.
- Starting `npm install` / `gulp` / `karma` to "get ready" before the gate.
- Printing a gate line that did not actually pass.

---

## Tool enforcement (`harness.py context`)

The gates are recorded and validated by `.agent/bin/context_gate.py`, not just printed:

| Command | Effect |
|---|---|
| `context start <type> --task T-x` | Prints the full workflow + required references into context; stops with **ASK THE USER NOW** if another task is active. |
| `context pass <GATE> --evidence ...` | Strict order. ROUTE needs the `ROUTED:` line; SPEC must be an existing `leaf-v3` `spec.md`; ISOLATION/SCOPE need `--user-confirmed "<user's reply>"`; text gates reject placeholders. |
| `context check` | Exit 0 and `CONTEXT READY` only when every gate passed. Until then `src/**` stays locked. |
| `task.py done` | Refuses a task that started a Context Gate but never reached `CONTEXT READY` (`--override "reason"` is journaled). |

Honest limit: this validates and records; it cannot physically stop a host from opening a file.
A reviewer can check `.agent/evidence/context/<task>.json` against the transcript.

