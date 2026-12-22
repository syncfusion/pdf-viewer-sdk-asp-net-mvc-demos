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

The repo CI fails if any of these deviate.

# Pointer

Read `.agent/AGENTS.md`, then `.agent/task-loop.md`, then `.agent/PROJECT-STATE.md`.

Run `python .agent/bin/harness.py gate run --lane inner` for the control plane.
Run `python .agent/bin/sample_harness.py gate all` for the five sample gates. Never weaken gates. `.agent/` wins on conflict.

This is an ASP.NET MVC sample browser. There is no test suite. Do not claim tests pass. Build: `dotnet build EJ2MVCSampleBrowser.csproj`.
