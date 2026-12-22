---
id: new-sample-workflow
kind: workflow
agent: agents/sample-creator.md
---
# Workflow: New Sample Creation

## Inputs
- Sample name
- Feature description
- Navigation category
- Routing details
- Component requirements

## Steps
1. Analyse existing sample structure and the nearest comparable sample.
2. Create the sample folder following repo conventions.
3. Register the sample in navigation / routing / metadata ({{REGISTRATION_POINTS}}).
4. Follow coding standards; reuse existing components.
5. Run gates 01-05.
6. Report: sample implementation, navigation registration, configuration updates, build verification.

## Gates

Runner: `python .agent/bin/sample_harness.py gate <id|all>`. Do not call `.agent/bin/harness.py gate 01` — that entry is the control-plane driver.
01, 02, 03, 04, 05 (all required; 02/03 SKIP only if package.json untouched and stated).

Every run ends with `templates/implementation-summary.md` filled in. Blocking FAIL stops the run.
