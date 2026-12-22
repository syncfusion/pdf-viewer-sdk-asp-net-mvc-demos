# PR and branch standard

This is not a Context Gate step. It applies from the start of the harness to every task.
`<ID>` is the ADO work item id, digits only. If unsure, ask. Never leave XXXXX.

```text
Bug:     branch EJ2-<ID> | commit "<ID>: <summary>" | title "Bug(<ID>): <title>"
         | body = .agent/pr-templates/bug.md as-is
Feature: branch EJ2-<ID> | commit "<ID>: <summary>" | title "Feature(<ID>): <title>"
         | body = .agent/pr-templates/feature.md as-is
General: branch docs/<name> | commit "docs: <summary>" | title = short description
```

The repo CI fails if any of these deviate. If the working branch does not match, tell the user the CI naming check will fail and ask whether to rename. Do not rename silently.

# Control plane

Package: `@syncfusion/ej2-pdfviewer-aspmvc-samples` · ASP.NET MVC sample browser · Tier L0.

Read next: `task-loop.md`, then `PROJECT-STATE.md`.

```text
python .agent/bin/harness.py context start bugfix --task <T-id>
python .agent/bin/harness.py doctor
python .agent/bin/harness.py gate run --lane inner
```

## Directives

1. Measure, do not assert. NOT RUN is never PASS.
2. Never weaken a gate.
3. No TDD and no test suite. Reproduce and verify bugs manually. Never claim "tests pass".
4. Build command: `dotnet build EJ2MVCSampleBrowser.csproj`. Lint script: absent. Typecheck: absent.
5. Minimal diffs. Do not edit unrelated samples.
6. No license keys in source. Do not suppress license banners.
7. Out-of-scope asks (new sample, feature, API change, refactor, security, performance, test backfill, incident): say so and ask the user. Do not implement.
8. PRs use the built-in Gitea integration. No gitea-ops. No GITEA_TOKEN.

## In-scope workflows

| Ask | Workflow | Agent |
|---|---|---|
| Bug | `workflows/bugfix.md` | `agents/auto-bug-fix.md` |
| Dependency pin | `workflows/dependency-upgrade.md` | `agents/root-cause-analyzer.md` |
| Blocked | `workflows/escalation.md` | `agents/root-cause-analyzer.md` |
| Docs | `workflows/docs-writer.md` | `agents/docs-writer.md` |
| Review | `workflows/reviewer.md` | `agents/reviewer.md` / `agents/code-reviewer.md` |
| PR | `workflows/create-pr.md` | `agents/create-pr.md` |

Reference agent behaviour: `.codestudio/agents/`. `.agent/` wins on conflict for harness rules.
