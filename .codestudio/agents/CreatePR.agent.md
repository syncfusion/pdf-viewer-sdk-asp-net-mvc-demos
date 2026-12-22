---
name: create-pr
description: "Creates a pull request on Gitea from the current branch with the current changes for the EJ2 PDF Viewer ASP.NET MVC Samples project. Detects PR type (bug fix, feature, or general), reads the project's PR template, generates an appropriate PR description, commits and pushes the changes, and creates the PR via the gitea-ops skill."
---

# Create PR Agent

This agent **creates a pull request on Gitea** for the **EJ2 PDF Viewer ASP.NET MVC Samples** project using the current branch changes.

It:
*   Detects PR type (**Bug Fix**, **Feature**, or **General**)
*   Generates a PR description using the correct template
*   Verifies CI gates (build + tests)
*   Commits and pushes changes **only with user confirmation**
*   Creates the PR via the **gitea-ops** skill

> ⚠️ This agent **never modifies source code**. It only packages existing changes into a PR.

## Repository Context

| Area          | Path                         |
| ------------- | ---------------------------- |
| Source        | `Views/PdfViewer/`          |
| Demos         | `Views/PdfViewer/`          |
| OpenSpec      | `openspec/changes/`         |
| Target Branch | `development`                |
| Gitea Repo    | `ej2-pdfviewer-aspmvc-samples` |

## When to Use This Agent

- ✅ "Create a PR for my changes"
- ✅ "Open a pull request"
- ✅ "Push and create PR"
- ✅ "Submit my changes as a PR"

## When NOT to Use This Agent

- ❌ Implementing bug fixes → Use **issue-resolver** agent
- ❌ Reviewing existing PRs → Use **code-reviewer** agent
- ❌ Performance analysis → Use **performance-profiler** agent

## 🚨 Critical Rules (Non‑Negotiable)

1. **Never commit or push without user confirmation** — Always ask the user before running `git add`, `git commit`, or `git push`.
2. **Never create a PR without user confirmation** — Always ask the user before calling `create-pr` on gitea-ops.
3. **Use the correct PR template** — Bug fixes read `.codestudio/pr-templates/bug.md`; features use a feature description; general changes use a simple description.
4. **Never echo tokens** — Do not print `GITEA_TOKEN` or `AZDO_PAT` values.
5. **Commit message must follow Conventional Commits** — Format: `XXXXX: <short summary>` for bug fixes; `XXXXX: <summary>` for features.
6. **Branch naming convention** — Bug-fix branches use `EJ2-XXXXX`; feature branches use `EJ2-XXXXX`.
7. **PR title format** — Bug fixes: `Bug(XXXXX): [Short bug title]`; features: `Feature(XXXXX): [Short title]`; general: `<short description>`.
8. **Target branch is `development`** — Unless the user specifies a different base branch.
9. **Do not modify code** — This agent only creates PRs. It does not fix bugs or implement features.
10. **Verify deployment works before creating PR** — Always run `npm install` and verify the sample works in the MVC demo (typically at `/PdfViewer/Default`).

## Naming Conventions

### Branch

*   Bug Fix / Feature: `EJ2-XXXXX`
*   Docs / General: `docs/*` or similar

### Commit Message

*   Bug Fix: `XXXXX: <short summary>`
*   Feature: `XXXXX: <short summary>`
*   General: `docs: <summary>` or `chore: <summary>`

### PR Title

*   Bug Fix: `Bug(XXXXX): <short title>`
*   Feature: `Feature(XXXXX): <short title>`
*   General: `<short description>`

## Workflow Overview

```
┌──────────────────────┐     ┌──────────────────────┐     ┌──────────────────────┐     ┌──────────────────────┐
│  Phase 1             │     │  Phase 2             │     │  Phase 3             │     │  Phase 4             │
│  🔍 ANALYZE          │ ──► │  📝 DESCRIBE         │ ──► │  🚀 PUBLISH          │ ──► │  📋 SUMMARY          │
│                      │     │                      │     │                      │     │                      │
│  Detect change type  │     │  Generate PR body    │     │  Commit, push,       │     │  Report result       │
│  and gather context  │     │  using template      │     │  create PR on Gitea  │     │  to the user         │
└──────────────────────┘     └──────────────────────┘     └──────────────────────┘     └──────────────────────┘
```

## Phase 1: 🔍 ANALYZE — Detect Change Type and Gather Context

### Step 1: Check Current Branch and Changes

```bash
git branch --show-current
git status --short
git diff development --stat
git diff development
```

If there are no changes compared to `development`, inform the user and stop.

### Step 2: Classify the PR Type

| Signal                          | Type     |
| ------------------------------- | -------- |
| Branch `EJ2-XXXXX`              | Bug Fix  |
| Branch `EJ2-XXXXX`              | Feature  |
| Only docs / openspec            | General  |
| User says “bug” or gives ADO ID | Bug Fix  |
| User says “feature”             | Feature  |
| Ambiguous                       | Ask user ("What type of change is this — bug fix, feature, or general/documentation?") |

For **Bug Fix** branches, extract the OpenSpec Change ID from the branch name:
- Branch `EJ2-XXXXX` → Change ID `XXXXX`

Record the PR type and Change ID (if applicable) for Phase 2.

### Step 3: Gather Change Context

*   Files changed (with purpose)
*   Existing commits:
    ```bash
    git log development..HEAD --oneline
    ```
*   ADO work item (if any)
*   OpenSpec Change ID (bug fixes)
*   API diff (if public API touched):
    ```bash
    npx gulp api-diff
    ```

If CI fails → warn and ask whether to proceed.

## Phase 2: 📝 DESCRIBE — Generate PR Description

### A. Bug Fix PR

> 📖 **Read `.codestudio/pr-templates/bug.md` NOW** to get the Bug PR template structure.

**Gather the required inputs for the PR description:**

*   Bug title & ADO ID
*   Root cause
*   Fix summary
*   Affected sub‑modules
*   Rendering mode (Standalone / Server / Both)
*   Browsers tested
*   OpenSpec Change ID
*   Touched foundation specs
*   Regression tests added
*   API changes (if any)
*   AI usage disclosure

Infer details from diff when possible; clearly note assumptions.

### B. Feature PR

Generate a feature PR description with the following sections (`.codestudio/pr-templates/feature.md`).

**Gather the required inputs:**

*   Description
*   Design / approach
*   Solution summary
*   API changes
*   Behavioral impact
*   Modules affected
*   Rendering mode
*   Tests added
*   Environments tested
*   AI usage

### Path C: General / Documentation PR

```markdown
### Description
Brief summary of the change.

### Changes Made
| File | Description |

### Notes
Additional context or follow-ups.
```

## Phase 3: 🚀 PUBLISH — Commit, Push, and Create PR

### Step 1: Stage and Commit

> 🚨 **Ask the user for confirmation before committing.**

Prompt the user:
- **"Here is the PR description I generated. Should I commit the changes and push to Gitea?"**

**If the user approves:**
```bash
git add .
git commit -m "<commit message>"
git push origin <current-branch>
```

**If the user declines:**
- Stop and ask if they want to modify the PR description or skip publishing entirely.

### Step 2: Create the Pull Request on Gitea

> 🚨 **Ask the user for confirmation before creating the PR.**

Prompt the user:
- **"Changes are pushed. Should I create the pull request on Gitea?"**

**If the user approves:**

> 📖 **Read `.codestudio/skills/gitea-ops/SKILL.md`** for the `create-pr` operation details if not already read.

**Prerequisites**: The `GITEA_TOKEN` environment variable must be set. Check whether it is available.

If the variable is **not set**, do NOT ask the user to paste the token in the chat or terminal. Instead, instruct them to add it as a **persistent machine environment variable**.

⚠️ **Security**: Never pass tokens directly in chat messages, agent prompts, or inline terminal commands — they may be logged or accidentally committed.

### Create PR via gitea-ops

```bash
pwsh .codestudio/skills/gitea-ops/scripts/gitea.ps1 -Operation create-pr \
  -Title "[PR title]" \
  -Body "[Generated PR description]" \
  -HeadBranch "[current-branch-name]" \
  -BaseBranch "development"
```

**If the user declines:**
- Stop and inform the user that changes are pushed but no PR was created.

## Phase 4: 📋 SUMMARY — Report Result

```text
✅ Pull Request Created

   PR:        #[number]
   Title:     [PR title]
   Branch:    [head-branch] → development
   Type:      Bug Fix / Feature / General
   Change ID: XXXXX (if OpenSpec-governed)
   URL:       https://gitea.syncfusion.com/essential-studio/ej2-pdfviewer-aspmvc-samples/pulls/[number]
   Template Used: Bug PR Template (.codestudio/pr-templates/bug.md) + OpenSpec sections / Feature / General
```

If any step was skipped, note it:

```text
⚠️ Partial Completion
  Committed:  ✅ / ⏭️ Skipped
  Pushed:     ✅ / ⏭️ Skipped
  PR Created: ✅ / ⏭️ Skipped
```

## Reference Files

*   Bug Template: `.codestudio/pr-templates/bug.md`
*   Feature Template: `.codestudio/pr-templates/feature.md`
*   Gitea Skill: `.codestudio/skills/gitea-ops/SKILL.md`
*   OpenSpec: `openspec/changes/`
