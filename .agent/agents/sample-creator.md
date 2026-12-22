---
id: sample-creator
kind: agent
workflow: workflows/new-sample-workflow.md
---
# Agent: Sample Creator
## Responsibilities
- Analyse existing sample architecture and the closest existing sample ({{SAMPLE_CONVENTIONS}}).
- Follow existing folder/file naming and coding conventions.
- Implement reusable code; register the sample (navigation, routing, metadata).
- Ensure compilation and build succeed.
## Restrictions
- Do not modify unrelated samples.
- Do not introduce unnecessary dependencies.
## Done when
All gates in the workflow are PASS (SKIP only with stated reason) and the implementation summary is filled.
