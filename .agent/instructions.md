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

The repo CI fails if any of these deviate. If the working branch does not match, say the CI naming check will fail and ask whether to rename. Do not rename silently.

PRs are created with the cloud agent's built-in Gitea integration. Do not use gitea-ops. Do not reference GITEA_TOKEN.

# Operating protocol

1. `.agent/AGENTS.md`
2. `.agent/task-loop.md`
3. `.agent/PROJECT-STATE.md`

Tier L0. Inner gates: `01-structure`, `01b-harness-verify`, `05-build` (`dotnet build EJ2MVCSampleBrowser.csproj`).

Lint is missing from `package.json`. Typecheck is missing (no tsconfig). Those are NOT RUN, not PASS.

No test, coverage, or mutation gates. Never claim tests pass.

Out of scope (do not route, tell the user and ask): new sample, feature implementation, api-change, refactor, security, performance, test-backfill, incident.

In scope: bugfix, dependency-upgrade, escalation, docs-writer, reviewer, code-reviewer, create-pr, session-handoff.
