---
id: change-scope
kind: policy
version: 1
appliesTo: [all]
severity: blocking
enforcedBy: [feature, bugfix, refactor, api-change, code-reviewer, reviewer]
---

# Policy: Change Scope

Protects every task from expanding into adjacent cleanup.

---

## 1. One task, one change set

- Touch only files required for the stated task.
- No drive-by formatting, rename sweeps, or “while I’m here” refactors of legacy code.
- Strict refactor policy (product): refactor **only** newly added code for the current fix/feature unless the task is explicitly `refactor`.

---

## 2. Scope creep

| Event | Action |
|---|---|
| Discover unrelated bug | EMIT new task via `task.py add`; stay on current task |
| Discover better architecture out of scope | Note in handoff; do not rewrite |
| Spec gap adjacent domain | Open follow-up; do not expand domain silently |
| Test file needs shared helper | Minimal helper only; no suite-wide rewrite |

---

## 3. Diff hygiene

- Minimal diffs; no wholesale reindent.
- No mass import reorder unless required for the fix.
- Do not reformat entire modules to match personal style.

---

## 4. Multi-file features

Break into ordered tasks ([`workflows/feature.md`](../workflows/feature.md)). Each task still closes with its own evidence; do not batch “everything green someday”.
