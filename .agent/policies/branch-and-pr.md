---
id: branch-and-pr
kind: policy
version: 1
appliesTo: [bugfix, create-pr]
severity: blocking
enforcedBy: [workflows/create-pr.md, workflows/bugfix.md, skills/create-pr/SKILL.md]
---

# branch-and-pr

This policy is blocking for bugfix and create-pr. It is not a Context Gate step. It applies from the start of every task.

## Standard

`<ID>` is the ADO work item id, digits only. If unsure, ask. Never leave `XXXXX`.

| Type | Branch | Commit | Title | Body |
|---|---|---|---|---|
| Bug | `EJ2-<ID>` | `<ID>: <summary>` | `Bug(<ID>): <title>` | `.agent/pr-templates/bug.md` as-is |
| Feature | `EJ2-<ID>` | `<ID>: <summary>` | `Feature(<ID>): <title>` | `.agent/pr-templates/feature.md` as-is |
| General | `docs/<name>` | `docs: <summary>` | short description | short description |

The repo CI fails if any of these deviate.

## Rules

1. If the working branch does not match the row for the change type, tell the user the CI naming check will fail and ask whether to rename. Do not rename silently.
2. Never commit or push to `development`.
3. Confirm the staged file list and commit message before committing.
4. Confirm the PR title and body before creating the PR.
5. Create the PR with the cloud agent's built-in Gitea integration. Do not use gitea-ops. Do not reference `GITEA_TOKEN`.
6. Push with an explicit refspec: `git push origin <branch>:<branch>`.
