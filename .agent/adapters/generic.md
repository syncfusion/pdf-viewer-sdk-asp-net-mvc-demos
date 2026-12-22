# Adapter — generic CLI host

Use when the host is a plain terminal agent without Code Studio `runSubagent`.

## Delegation

- No first-class subagent API: run the reviewer checklist yourself or spawn a second CLI session with `.agent/workflows/reviewer.md` as the system prompt.
- Shell: bash or PowerShell; on Windows prefer Git bash for `scripts/check-syncfusion-*.sh`.
- Python: `python .agent/bin/harness.py` from repo root.

## Evidence

Same as Code Studio adapter: `.agent/evidence/`, parsers via harness, no fake greens.

## Limits

Document host limits in the task log when gates cannot run (no browser, no npm install, offline docs, `serviceUrl` unreachable).
