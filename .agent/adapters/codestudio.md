# Adapter — Code Studio (Syncfusion Code Studio)

Host: **Code Studio** chat agent with repo tools (`run_in_terminal`, `runSubagent`, file tools).
This is **not** generic “VS Code” branding in user-facing text — product name is Code Studio.

## Session entry (before product edits)

1. `.agent/AGENTS.md` — prime directives / factory map  
2. `.agent/task-loop.md` — operating loop  
3. `.agent/PROJECT-STATE.md` — measured truth / NOT RUN  
4. This adapter for tool bindings  
5. `python .agent/bin/task.py status` then `python .agent/bin/harness.py doctor`


## Delegation

| Need | Mechanism |
|---|---|
| Sub-agent / specialist role | `runSubagent` with a detailed prompt + optional `agentName` when a named agent exists |
| Shell (gates, npm, gulp, python harness) | `run_in_terminal` (Windows PowerShell 5.1: chain with `;`, not `&&`) |
| Read / edit | `read_file`, `create_file`, `replace_string_in_file` |
| Repo search | `grep_search`, `file_search` |
| Browser sample check | `open_browser_page` + related tools when validating `npx gulp serve` at `http://localhost:3000/#/tailwind3/pdfviewer/<sample>` |

## Harness CLI

Prefer invoking from repo root:

```text
python .agent/bin/harness.py <validate|lock|doctor|gate …>
python .agent/bin/task.py <status|…>
```

If `python` is wrong on PATH, use the machine Python that validated the harness .

Syncfusion shell gates need bash (Git bash on Windows):

```text
bash ./scripts/check-syncfusion-versions.sh
bash ./scripts/check-syncfusion-banner.sh
bash ./scripts/check-syncfusion-license.sh
```

## Evidence

- Write gate artifacts only under `.agent/evidence/` (ignored by git).
- Never paste secrets into chat or evidence filenames.
- `requireEvidenceForDone: true` — status text without parser evidence is insufficient.

## Skills / workflows resolution

1. Prefer **`.agent/workflows/*.md`** and **`.agent/skills/**`** for factory runtime.
2. Do not duplicate workflow or skill content into host folders; `.agent/` is the only copy.
3. User-global skills under the host skills path may exist; do not assume Syncfusion inventory skills are installed until verified.

## Subagent prompt contract

When calling `runSubagent` for review or fix:

1. State **goal**, **files in scope**, **gates that must stay green**.
2. Attach paths: `project-context.md`, relevant spec, catalog section ids.
3. Require return format: findings list, gate citations, residual risk, “N/A catalog rows skipped”.
4. Forbid product drive-by refactors.
