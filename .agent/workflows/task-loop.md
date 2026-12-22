---
id: task-loop
kind: workflow
version: 1
appliesTo: [all]
requires: []
binding: [one-task-in-flight, never-weaken, evidence-before-done, autonomy-boundary, emit-do-not-creep, gate-failure-ask-user, sandbox-branch-disposal, context-before-source]
invokes: [docs-writer]
---

# task-loop — outer loop router

**Canonical operating loop:** [`../task-loop.md`](../task-loop.md).

This file keeps workflow frontmatter for `harness.py verify` routing (`id: task-loop`).
Do not maintain a second copy of ORIENT → CLOSE here — edit the canonical file only.

## 🚦 Context Gate

Policy: [`context-before-source`](../policies/context-before-source.md). The canonical loop's Context Gate section applies to every routed workflow: no `Views/PdfViewer/**` and `Controllers/PdfViewer/**` open, search or list, and no `npm install` / `gulp`, before `GATE CONTEXT: LOCKED`. A full lane (maxActive) means ask the user; never block another task yourself.

```text
python .agent/bin/task.py status
python .agent/bin/harness.py doctor
python .agent/bin/harness.py gate run --lane inner
```
