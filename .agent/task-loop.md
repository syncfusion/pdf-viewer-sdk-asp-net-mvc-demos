# task-loop

One loop. Proof is `python .agent/bin/harness.py`. This repo is tier L0. There is no test suite.

## 0. ORIENT

1. Read `.agent/AGENTS.md`.
2. Read `.agent/PROJECT-STATE.md`.
3. Run `python .agent/bin/task.py status` and `python .agent/bin/harness.py doctor`.
4. `git branch --show-current`. Stay on that branch unless the PR standard says the name will fail CI — then ask before renaming.

## Context Gate

Before reading sample views or controllers:

```text
python .agent/bin/harness.py context start <bugfix|dependency-upgrade|escalation> --task <T-id>
python .agent/bin/harness.py context pass <GATE> --task <T-id> --evidence "..."
python .agent/bin/harness.py context check --task <T-id>
```

Do not start feature, refactor, api-change, security, performance, test-backfill, or incident. Those workflows tell the user the ask is out of scope and ask what to do instead.

## 1. ROUTE

| Evidence | Type | Workflow |
|---|---|---|
| Bug, regression, observed vs expected | bugfix | `workflows/bugfix.md` |
| Package / NuGet pin change | dependency-upgrade | `workflows/dependency-upgrade.md` |
| Blocked, stuck | escalation | `workflows/escalation.md` |
| Docs only | docs | `workflows/docs-writer.md` |
| Review a diff | reviewer | `workflows/reviewer.md` |
| Open a PR | create-pr | `workflows/create-pr.md` |
| New sample, feature, API, tests, security, performance, incident | out of scope | say so and ask the user. Do not implement. |

Print `ROUTED: <type> → workflows/<file>`.

## 2. Execute

Follow the workflow. Manual repro and manual verify for bugs. Build command: `dotnet build EJ2MVCSampleBrowser.csproj`.

## 3. Gates

`python .agent/bin/harness.py gate run --lane inner`

If a gate FAILs or cannot run, stop and ask skip or fix. Never weaken the gate.

## 4. Close

Update `PROJECT-STATE.md` with measured results only.
