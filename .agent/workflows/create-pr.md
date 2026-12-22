---
id: create-pr
kind: workflow
version: 1
appliesTo: [all]
authority: open a Gitea PR after gates and review
mayEdit: [.agent/tasks/*.md]
mayNot: [Views/PdfViewer and Controllers/PdfViewer, thresholds, policies, suppressing license banners]
binding: [not-run-is-not-pass, branch-and-pr, sandbox-branch-disposal, context-before-source]
invokes: [create-pr]
---

**CLI (enforced):** run `python .agent/bin/harness.py context require create-pr --task <T-id>` first. It prints the locked Context Pack or refuses; if refused, stop and ask the user. Do not assume or reconstruct the pack.

# Create PR Workflow

This workflow **creates a pull request on Gitea** for the **EJ2 PDF Viewer ASP.NET MVC Sample Browser** (`ej2-pdfviewer-aspmvc-samples`) using the current branch changes.

It:
*   Detects PR type (**Bug Fix**, **Feature** or **General**)
*   Generates a PR description using the correct template
*   Verifies the inner-lane gates (sample structure, harness verify, dotnet build)
*   Commits and pushes changes **only with user confirmation**
*   Creates the PR with the host's **built-in Gitea integration** (no gitea-ops, no scripts, no tokens)

> ⚠️ This workflow **never modifies source code**. It only packages existing changes into a PR.

## 🚦 Context Gate

Policy: [`context-before-source`](../policies/context-before-source.md). Runs after the work is done. Requires the locked Context Pack and gate evidence in the task notes to fill the PR template truthfully (root cause, scope, tests). If missing, ask the user; do not reconstruct the goal from the diff.

---

## Repository Context

| Area          | Path                    |
| ------------- | ----------------------- |
| Source        | `Views/PdfViewer/`        |
| Specs (docs)  | `openspec/specs/`       |
| Samples       | `Views/PdfViewer/`        |
| OpenSpec      | `openspec/changes/`     |
| Target Branch | `development`           |
| Gitea Repo    | `ej2-pdfviewer-aspmvc-samples` |

## When to Use This Workflow

- ✅ "Create a PR for my changes"
- ✅ "Open a pull request"
- ✅ "Push and create PR"
- ✅ "Submit my changes as a PR"

## When NOT to Use This Workflow

- ❌ Implementing bug fixes → Run the `bugfix` workflow separately (workflows/bugfix.md)
- ❌ Reviewing existing PRs → Run the `code-reviewer` workflow separately (workflows/code-reviewer.md)

## 🚨 Critical Rules (Non‑Negotiable)

1. **Never commit or push without user confirmation** — Always ask the user before running `git add`, `git commit`, or `git push`.
2. **Never create a PR without user confirmation** — Always ask the user before creating the PR with the host's Gitea integration.
3. **Use the correct PR template** — Bug fixes read `.agent/pr-templates/bug.md`; features read `.agent/pr-templates/feature.md`; general changes use a simple description. Copy the template as-is (CI validates structure).
4. **Never put tokens anywhere** — no tokens in chat, commands, files or commits. PRs are created with the host's built-in Gitea integration, which authenticates itself.
5. **Commit message** — `<ID>: <short summary>` for bug fixes and features; `docs: <summary>` for general. `<ID>` is the task id (ADO work item id, digits only). Never leave `XXXXX`.
6. **Branch naming** — `EJ2-<ID>` for bug fixes and features; `docs/<short-name>` for general. If the current branch does not match, ask the user to create/rename it; if the host pins it, warn that the CI naming check will fail.
7. **PR title** — Bug: `Bug(<ID>): <short title>`; Feature: `Feature(<ID>): <short title>`; General: `<short description>`.
8. **Target branch is `development`** — Unless the user specifies a different base branch.
9. **Do not modify code** — This workflow only creates PRs. It does not fix bugs.
10. **Verify the gates pass before creating PR** — run `python .agent/bin/harness.py gate run --lane inner` (`python .agent/bin/sample_gates.py 01`, `python .agent/bin/harness.py verify`, `dotnet build EJ2MVCSampleBrowser.csproj`) and confirm before pushing. There is no test suite; state manual verification honestly in the PR body.

## Naming Conventions

### Branch

*   Bug Fix / Feature: `EJ2-<ID>`
*   Docs / General: `docs/*` or similar

### Commit Message

*   Bug Fix: `<ID>: <short summary>`
*   Feature: `<ID>: <short summary>`
*   General: `docs: <summary>` or `chore: <summary>`

### PR Title

*   Bug Fix: `Bug(<ID>): <short title>`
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
> **Branch rule:** the PR head branch must be `EJ2-<ID>` (docs: `docs/<short-name>`); ask before creating or renaming a branch, and warn if the host pins a non-conforming name. PR title and body: [`policies/branch-and-pr.md`](../policies/branch-and-pr.md) (standard table + `.agent/pr-templates/` as-is; ask if unsure).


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
| Branch `EJ2-<ID>` + bug task / ADO Bug | Bug Fix |
| Branch `EJ2-<ID>` + feature task / ADO Feature | Feature |
| Only docs / openspec            | General  |
| User says “bug” or gives ADO ID | Bug Fix  |
| Ambiguous                       | Ask user ("What type of change is this — bug fix, feature, or general/documentation?") |

Extract the task id from the branch name or the task:
- Branch `EJ2-<ID>` → ID `<ID>` (use it in the commit, title and body)

Record the PR type and Change ID (if applicable) for Phase 2.

### Step 3: Gather Change Context

*   Files changed (with purpose)
*   Existing commits:
    ```bash
    git log development..HEAD --oneline
    ```
*   ADO work item (if any)
*   OpenSpec Change ID (bug fixes)
*   API diff (if sample settings or the sample.json registry changed):
    ```bash
    git diff --stat development..HEAD -- Views/PdfViewer/sample.json
    ```

If CI fails → warn and ask whether to proceed.

## Phase 2: 📝 DESCRIBE — Generate PR Description

### A. Bug Fix PR

> 📖 **Read `.agent/pr-templates/bug.md` NOW** to get the Bug PR template structure.

**Gather the required inputs for the PR description:**

*   Bug title & ADO ID
*   Root cause
*   Fix summary
*   Affected sub‑modules
*   Rendering mode (Standalone / Server / Both)
*   Browsers tested
*   OpenSpec Change ID
*   Touched foundation specs
*   Manual regression checks run (no automated tests exist)
*   API changes (if any)
*   AI usage disclosure

Infer details from diff when possible; clearly note assumptions.

### B. Feature PR

> 📖 **Read `.agent/pr-templates/feature.md` NOW** and fill it as-is.

**Gather the required inputs:** description, requirement/spec link, scope and impact, Code Studio usage, design/approach, gate results, manual verification, API changes, breaking changes, AI usage.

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

Create the PR with the host's **built-in Gitea integration** (the cloud agent's PR tool): title (per the standard), body (the filled template, unmodified structure), head = current branch, base = `development`. Do **not** use gitea-ops, `gitea.ps1`, `pwsh`, or any token; do not ask the user for one. If the integration is unavailable, report that and stop.

**If the user declines:**
- Stop and inform the user that changes are pushed but no PR was created.

## Phase 4: 📋 SUMMARY — Report Result

```text
✅ Pull Request Created

   PR:        #[number]
   Title:     [PR title]
   Branch:    [head-branch] → development
   Type:      Bug Fix / Feature / General
   Task ID:   <ID> (branch EJ2-<ID>)
   URL:       https://gitea.syncfusion.com/essential-studio/ej2-pdfviewer-aspmvc-samples/pulls/[number]
   Sandbox branch: disposed (local + remote) / none used
   Template Used: .agent/pr-templates/bug.md | .agent/pr-templates/feature.md | General
```

If any step was skipped, note it:

```text
⚠️ Partial Completion
  Committed:  ✅ / ⏭️ Skipped
  Pushed:     ✅ / ⏭️ Skipped
  PR Created: ✅ / ⏭️ Skipped
```

## Reference Files

*   Bug Template: `.agent/pr-templates/bug.md`
*   Feature Template: `.agent/pr-templates/feature.md`
*   OpenSpec: `openspec/changes/`

---

## Harness Bindings (non-negotiable — wins over any rule above)

| Claim | How it is proven |
|---|---|
| Sample registry consistent | gate `02-sample-structure` (`python .agent/bin/sample_check.py`) |
| Lint clean | gate `03-lint` (`dotnet build EJ2MVCSampleBrowser.csproj`) |
| Build | gate `04-build` (`dotnet build EJ2MVCSampleBrowser.csproj`) |
| Syncfusion compliance | gates `05-syncfusion-version-consistency`, `06-syncfusion-banner-suppression`, `07-syncfusion-license` |
| Behaviour verified | manual reproduction / acceptance steps recorded in task notes (not a gate) — never say "tests pass"; none exist |
| Task complete | `python .agent/bin/task.py done <id>` — refuses without passing gate evidence under `.agent/evidence/` |

- **Of-record commands:** `npm install`, `npx gulp serve`, `dotnet build EJ2MVCSampleBrowser.csproj`, `dotnet build EJ2MVCSampleBrowser.csproj`, `python .agent/bin/sample_check.py`, `python .agent/bin/harness.py doctor|gate run --lane inner`, `python .agent/bin/task.py status`.
- **Not of record:** any invented verify command; ask the user first.
- A user saying "the log looks fine" is **not** proof. Proof is gate evidence. `NOT RUN` is never `PASS`.
- Missing `node_modules` → `npm install`; never claim lint/build passed without it.
- Branch and PR rules: [`policies/branch-and-pr.md`](../policies/branch-and-pr.md).

### Preconditions (harness)

- Inner gates green or explicit user waiver.
- Manual verification steps are recorded in the task notes (there is no automated test suite).
- Diff contains no secrets, `node_modules`, or credential files.
- Risk-path changes already human-approved when required.
- `git status --short` and `python .agent/bin/harness.py doctor` checked first.

### Hard rules (harness)

1. Never put tokens in chat, commands, files or commits.
2. Never edit PR template structure; fill `.agent/pr-templates/*.md` as-is.
3. Never force-push unless the user explicitly orders it.
4. A PR URL is not `task.py done`.
5. After the PR exists, dispose the temporary sandbox branch (local + remote) per [`policies/sandbox-branch-disposal.md`](../policies/sandbox-branch-disposal.md), and add `Sandbox branch: disposed (local + remote)` to the Phase 4 summary. Never delete the PR's head branch.
5. Do not claim L2 outer proofs at L0.
