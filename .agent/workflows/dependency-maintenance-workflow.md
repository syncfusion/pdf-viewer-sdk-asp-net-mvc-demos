---
id: dependency-maintenance-workflow
kind: workflow
agent: agents/dependency-agent.md
---
# Workflow: Dependency Maintenance

## Inputs
- Packages and target versions

## Steps
1. Update package versions in package.json (Syncfusion packages together).
2. Refresh the lock file with the package manager ({{INSTALL_CMD}}).
3. Validate compatibility; run gates 01-05.
4. Report: updated dependencies, compatibility summary, validation results.

## Gates

Runner: `python .agent/bin/sample_harness.py gate <id|all>`. Do not call `.agent/bin/harness.py gate 01` — that entry is the control-plane driver.
01, 02, 03, 04, 05 (all required).

Every run ends with `templates/implementation-summary.md` filled in. Blocking FAIL stops the run.
