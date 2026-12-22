---
id: 02-dependency-validation
kind: gate
type: blocking
---
# Gate 02: Dependency Validation

## Purpose
Validate project dependencies.

## Checks
- package.json integrity and dependency specs.
- `packages.config` exists (NuGet manifest).
- npm lock file matches package.json when present.
- When `lockPolicy` is `absent-by-policy` and `package-lock.json` is missing, the npm lock check is SKIP, not PASS.
- Missing package detection (SKIP if node_modules absent).

## Command
`python .agent/bin/sample_harness.py gate 02`

## Result
PASS | FAIL | SKIP. Blocking: a FAIL stops execution.
