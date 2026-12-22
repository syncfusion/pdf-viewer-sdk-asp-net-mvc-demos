---
id: 04-compilation-validation
kind: gate
type: blocking
---
# Gate 04: Compilation Validation

## Purpose
Ensure source compiles.

## Checks
- Lint and TypeScript compilation as configured.
- Import and component resolution.

## Command
`python .agent/bin/sample_harness.py gate 04`

Configured commands: `commands.lint`, `commands.typecheck` (e.g. `npm install`, `npm run lint`, `npx tsc --noEmit`).

## Result
PASS | FAIL | SKIP. Blocking: a FAIL stops execution.
