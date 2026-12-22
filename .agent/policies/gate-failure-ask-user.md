---
id: gate-failure-ask-user
kind: policy
version: 1
appliesTo: [all]
severity: blocking
enforcedBy: [bugfix, feature, refactor, test-backfill, task-loop]
---

# Policy: Gate Failure — Ask the User

When a harness gate fails or cannot run, the user decides what happens next. The agent does not.

---

## 1. The rule

> **If any gate FAILS or is NOT RUN, STOP and ask the user: skip the gate, or fix it?**
> Do not auto-fix, auto-skip, or edit gate configuration on your own.

Applies to every lane (inner/outer), to `doctor` / `verify` / `validate` problems, and to
tool or environment failures that stop a gate from running (e.g. missing `gulp`, no `node_modules`).

---

## 2. What to do

1. Report the failing gate: its id, the command, the verbatim failure line, and the evidence path.
2. Give a one-line cause hypothesis and what a fix would involve (files touched, effort, risk).
3. Ask exactly one question:

```text
⚠️ GATE <id> <FAILED | NOT RUN>: <one-line reason>
Skip this gate, or fix it?
[1] FIX  — I will attempt: <short plan>
[2] SKIP — continue without it; recorded as SKIPPED (user-approved)
```

4. Wait for the answer. Do not continue the gated phase, and do not `task.py done`, until answered.

---

## 3. After the answer

| Answer | Action |
|---|---|
| FIX | Fix only the cause named in the plan. Re-run the gate. If it fails again, ask again. |
| SKIP | Record `SKIPPED (user-approved)` with the gate id and the user's wording in task notes and the PR body. Continue. |

- A skip is **never PASS**. It is reported next to NOT RUN in every status, summary and PR.
- A skip covers that gate for that task only. It is not remembered for later tasks.
- A skip never permits editing thresholds, `harness.yaml`, tests or policies (see `gate-integrity`).
  Only the user's explicit decision to skip a run is honored.

---

## 4. Forbidden

- Fixing a failing gate silently, even when the fix looks trivial.
- Skipping a gate because it looks unrelated or environmental.
- Asking once and treating the answer as covering other gates or later tasks.
- Reporting a skipped gate as PASS.
