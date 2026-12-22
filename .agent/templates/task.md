---
id: task
kind: template
version: 1
---

# Task notes — T-XXX

> Index authority is `python .agent/bin/task.py` / `.agent/tasks/`.  
> This file is optional markdown for durable RCA, requirement paste, and evidence links.

## Meta

| Field | Value |
|---|---|
| Id | T-XXX |
| Type | bugfix \| feature \| api-change \| refactor \| toolchain \| other |
| Workflow | `.agent/workflows/….md` |
| Domain | openspec/specs/<domain> |
| State | mirrors task.py |

## Requirement (verbatim)

```text
(paste user / ticket text)
```

## Expected behaviour (cited)

- Spec path:
- Quote / scenario:

## Reproduction / acceptance

1.
2.

## RCA (bugs)

- Root cause:
- Files:
- Rejected hypotheses:

## Implementation notes

- Approach:
- Files touched:

## Tests

- Spec paths:
- Focused while red: yes/no → unfocused before done: yes/no

## Gate evidence

```text
python .agent/bin/harness.py gate run --lane inner
```

| Gate | Result | Evidence path |
|---|---|---|
| typecheck | PASS/FAIL/NOT RUN | |
| compile | | |
| syncfusion-version-consistency | | |
| syncfusion-banner-suppression | | |
| syncfusion-license | | |
| tests | | |
| coverage-diff | | |

## Open questions / parks

-

## Close

- DoD walked: yes/no
- Follow-up tasks:
