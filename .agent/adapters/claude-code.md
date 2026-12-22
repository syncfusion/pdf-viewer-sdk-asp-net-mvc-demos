# Adapter — Claude Code

Host: Claude Code (or Claude-compatible CLI agents) working this repository.

## Delegation

| Need | Mechanism |
|---|---|
| Shell (gates, npm, gulp, python harness) | Bash tool from repo root |
| Read / edit | Read / Edit / Write tools |
| Repo search | Grep / Glob |
| Specialist roles | Run the matching `.agent/workflows/*.md` (each is self-contained) |

## Harness CLI

```text
python .agent/bin/harness.py <validate|lock|doctor|gate …>
python .agent/bin/task.py <status|…>
```

Syncfusion script gates need bash (Git bash on Windows):

```text
bash ./scripts/check-syncfusion-versions.sh
bash ./scripts/check-syncfusion-banner.sh
bash ./scripts/check-syncfusion-license.sh
```

## Evidence

- Gate artifacts only under `.agent/evidence/` (gitignored).
- Never paste secrets into chat or evidence paths.
- `requireEvidenceForDone: true` — narration without parser evidence is not done.

## Skills / workflows resolution

1. Prefer **`.agent/workflows/*.md`** and **`.agent/skills/**`** for factory runtime.
2. Do not duplicate workflow or skill content into host folders; `.agent/` is the only copy.

## Protocol pointer

All measurable claims go through the contract in `.agent/harness.yaml` and the operating rules in `.agent/instructions.md`.
