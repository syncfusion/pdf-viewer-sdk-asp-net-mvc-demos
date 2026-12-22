---
id: documentation-workflow
kind: workflow
agent: agents/documentation-agent.md
---
# Workflow: Documentation Update

## Inputs
- Files / samples to document
- Change description

## Steps
1. Update README files and sample descriptions.
2. Correct documentation issues; validate links and references.
3. Run gate 01; run 05 only if documentation affects generated assets.

## Gates

Runner: `python .agent/bin/sample_harness.py gate <id|all>`. Do not call `.agent/bin/harness.py gate 01` — that entry is the control-plane driver.
01 (blocking); 05 when generated assets are affected; others SKIP (not applicable).

Every run ends with `templates/implementation-summary.md` filled in. Blocking FAIL stops the run.
