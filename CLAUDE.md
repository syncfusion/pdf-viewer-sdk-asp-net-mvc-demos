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

Vendor adapter. The control plane is `.agent/`. If this file conflicts with `.agent/`, `.agent/` wins.

Read `.agent/AGENTS.md` first. Tier L0. No test gates. Never claim tests pass.
