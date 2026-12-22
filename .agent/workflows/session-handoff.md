---
id: session-handoff
kind: workflow
version: 1
appliesTo: [all]
requires: []
binding: [state-is-durable, context-before-source]
invokes: [docs-writer]
---

# Workflow: Session Handoff

Use at end of session or when transferring work so the next agent starts cold without re-discovery.

---

## 🚦 Context Gate

Policy: [`context-before-source`](../policies/context-before-source.md). Handoff records the state of the Context Gate (last gate printed, Context Pack location) so the next session resumes at the first unmet gate instead of re-reading source.

---

## Steps

1. **task.py status** — ensure active task state matches reality (todo / in-progress / blocked).
2. **Notes** — on the active task: last command, last gate outcome, files touched, next concrete step.
3. **PROJECT-STATE** — update only if gate table or debt changed this session.
4. **Working tree** — leave a coherent diff; no half-applied format sweeps.
5. **Evidence** — leave `.agent/evidence/` paths referenced; do not delete failing evidence that proves a blocker.
6. **Do not** invent PASS for NOT RUN checks before leave.

---

## Next agent entry

```text
read .agent/AGENTS.md
read .agent/PROJECT-STATE.md
python .agent/bin/task.py status
python .agent/bin/harness.py doctor
```

Then resume the active workflow from the recorded next step.
