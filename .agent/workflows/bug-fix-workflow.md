---
id: bug-fix-workflow
kind: workflow
agent: agents/bug-fix-agent.md
---
# Workflow: Bug Fix

## Inputs
- Bug description
- Reproduction steps
- Affected sample

## Steps
1. Investigate root cause; identify impacted files.
2. Implement the minimal fix; preserve existing behaviour.
3. Run gates 01, 04, 05 (02/03 if package files touched).
4. Report: root cause summary, modified files, validation results, resolution report (`templates/bug-report-template.md`).

## Gates

Runner: `python .agent/bin/sample_harness.py gate <id|all>`. Do not call `.agent/bin/harness.py gate 01` — that entry is the control-plane driver.
01, 04, 05; 02, 03 when dependencies changed.

Every run ends with `templates/implementation-summary.md` filled in. Blocking FAIL stops the run.
