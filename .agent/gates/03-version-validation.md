---
id: 03-version-validation
kind: gate
type: blocking
---
# Gate 03: Version Validation

## Purpose
Ensure version alignment.

## Checks
- `Syncfusion.AspNetMvc.*` versions in `packages.config` are identical.
- Non-exempt `@syncfusion/` npm versions are identical when any exist.
- `@syncfusion/ej2-staging` is version-exempt (`*`). Its absence from the aligned set is not a SKIP of the NuGet check.
- All `@syncfusion/*` packages on one version.
- Repository version valid; no invalid version references; locked versions agree.

## Command
`python .agent/bin/sample_harness.py gate 03`

## Result
PASS | FAIL | SKIP. Blocking: a FAIL stops execution.
