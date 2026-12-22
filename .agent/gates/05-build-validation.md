---
id: 05-build-validation
kind: gate
type: blocking
---
# Gate 05: Build Validation

## Purpose
Validate production build.

## Checks
- Build executes and completes.
- Bundle/static assets exist (`buildOutputs`).

## Command
`python .agent/bin/sample_harness.py gate 05`

Configured command: `commands.build` (e.g. `npm run build`).

## Result
PASS | FAIL | SKIP. Blocking: a FAIL stops execution.
