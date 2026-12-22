---
id: 01-structure-validation
kind: gate
type: blocking
---
# Gate 01: Structure Validation

## Purpose
Ensure repository structure remains valid.

## Checks
- Required folders/files exist (`requiredPaths`).
- Registry files parse; every sample folder is registered (`samples`).
- Navigation entries and routing configuration remain correct.

## Command
`python .agent/bin/sample_harness.py gate 01`

## Result
PASS | FAIL | SKIP. Blocking: a FAIL stops execution.
