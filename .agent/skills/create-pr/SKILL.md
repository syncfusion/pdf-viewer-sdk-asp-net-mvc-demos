---
id: create-pr
kind: skill
version: 1
---

# Create PR Skill for EJ2 PDF Viewer

Creates a PR on Gitea for **EJ2 PDF Viewer** with intelligent branch detection, strict template validation, and explicit user confirmation at every step.

## Quick Reference

### 🚨 Critical Rules (Non‑Negotiable)

1. **Never assume** — Explicitly ask for missing details (bug ID, title, root cause, etc.)
2. **Never modify templates** — Use `.agent/pr-templates/*.md` exactly as-is (CI validates structure)
3. **Always confirm** — Before `git add`, `git commit`, `git push`, or PR creation
4. **Never echo tokens** — Do not print `GITEA_TOKEN` values
5. **Follow naming conventions** — See Quick Reference below
6. **Target is always `development`** — Unless user specifies otherwise
7. **Validate before submit** — Ensure no template sections missing or corrupted

### Naming Conventions (Branch | Commit | PR Title)

| Type | Branch | Commit | PR Title |
|------|--------|--------|----------|
| Bug | `EJ2-XXXXX` | `XXXXX: <summary>` | `Bug(XXXXX): <title>` |
| Feature | `EJ2-XXXXX` | `XXXXX: <summary>` | `Feature(XXXXX): <title>` |
| General | `docs/*` | `docs: <summary>` | `<description>` |

### Repository Paths & Gitea Info

| Area | Path | Value |
|------|------|-------|
| PR Templates | `.agent/pr-templates/{bug,feature}.md` | Bug/Feature templates |
| PR creation | built-in Gitea integration | do not call gitea-ops |
| Target Branch | — | `development` |
| Gitea Repo | — | `ej2-pdfviewer-aspmvc-samples` |
| Gitea Owner | — | `essential-studio` |
| Gitea Base URL | — | `https://gitea.syncfusion.com` |

## 4-Phase Workflow

| Phase | Action | Confirms |
|-------|--------|----------|
| **1: DETECT** | Check branch state, extract ID, verify changes exist | Ask for branch creation if on `dev` |
| **2: PREPARE** | Ask PR type, gather required details, fill template | Ask to confirm PR title & description |
| **3: PUBLISH** | Commit, push, create PR via Gitea | Confirm before each git op and PR creation |
| **4: SUMMARY** | Report result with PR URL or error details | — |

## Phase 1: 🔍 DETECT — Check Branch and PR Type

**Commands to run:**
```bash
git branch --show-current
git status --short
git diff development --stat
```

**Branch Detection & Actions:**
> **Branch rule (overrides the scenarios below):** if a working branch is already checked out, use it. Do not offer or create new branches unless the user explicitly asks. See [`../../policies/branch-and-pr.md`](../../policies/branch-and-pr.md).


| Scenario | Current Branch | Action |
|----------|---|----------|
| A | `development` | Inform: *"Need private branch for PR."* → Ask: *"Create new branch?"* → If yes, ask for Bug ID, create `EJ2-${ID}` |
| B | `EJ2-XXXXX` (proper) | Extract ID, inform: *"On branch EJ2-XXXXX (ID: XXXXX)"* → Ask: *"Use current or create new?"* → Continue with chosen |
| C | Other naming | Inform: *"Branch name doesn't follow EJ2-XXXXX format."* → Ask: *"Create properly named branch?"* → If yes, ask for ID, create `EJ2-${ID}` |

**Verify changes exist:**
```bash
git diff development --stat
```
- No changes → Stop: *"No changes to commit"*
- Changes exist → Proceed to Phase 2

**Notes:**
- Extract Bug/Feature ID from branch: `EJ2-12345` → ID `12345`
- Always ask for ID if not in branch name (mandatory)
- Stop if user declines branch creation

---

## Phase 2: 📝 PREPARE — Gather PR Details and Fill Template

### Step 2.1: Determine PR Type

**Ask:** *"What type of PR is this? (Bug Fix / Feature / General/Documentation)"*
- If branch is `EJ2-XXXXX` → Ask: *"Bug fix or feature?"*
- If unclear → Repeat until answered

### Step 2.2: Gather Required Details

**For Bug Fix PRs (ask each, repeat if missing):**
1. Bug title, Bug ID, Root cause, Solution description
2. Affected sub-modules, Rendering mode (mandatory)
3. Browsers tested, Code Studio usage (mandatory)
4. Impact assessment, Breaking changes, Regression testing, Tests added

**For Feature PRs (ask each, repeat if missing):**
1. Feature description, Feature scope, Design/approach
2. Code Studio usage (mandatory)
3. Testing coverage, Platform verification, API changes, Breaking changes

**For General/Docs PRs (ask each, repeat if missing):**
1. Description, Files changed, Additional notes

### Step 2.3: Fill Template (CRITICAL: No Modifications)

1. **Read template**: `.agent/pr-templates/bug.md` or `feature.md` (based on type)
2. **Fill content only**: Insert gathered details into markdown sections
3. **Preserve structure**: Keep all headers, checkboxes, placeholders exactly as-is
4. **Mark checkboxes**: `[x]` for selected, `[ ]` for unselected

**Example:**
```markdown
### Bug description
User sees null crash when opening zero-page PDF.

### Root cause
Rendering module doesn't validate page count before array access.

### Solution description
Added validation check in rendering.ts before page access.
```

### Step 2.4: Generate PR Title & Confirm

**Generate based on type:**
- Bug: `Bug(${ID}): ${SHORT_TITLE}` (e.g., `Bug(12345): Fix null crash`)
- Feature: `Feature(${ID}): ${SHORT_TITLE}` (e.g., `Feature(54321): Add OCR`)
- General: `${SHORT_DESCRIPTION}` (e.g., `Update README`)

**Ask:** *"Is this PR title correct? `${PR_TITLE}` (Yes/No/Edit)"*
- If **No/Edit** → Ask for correction → Update
- If **Yes** → Show filled template, ask: *"Does PR description look correct? (Yes/No/Edit)"*

---

## Phase 3: 🚀 PUBLISH — Commit, Push, and Create PR

| Step | Action | Confirm | Command/Status |
|------|--------|---------|---|
| 3.1 | Show PR description to user | Yes/No/Edit | If edit → allow corrections; if no → stop |
| 3.1a | **Pre-commit validation** (CRITICAL) | List files, check for new files & .js in src | See validation details below |
| 3.2 | Stage & commit | *"Ready to commit? `git add .` + `git commit -m '${MSG}'`?"* | `git add .` → `git commit -m "..."` |
| 3.3 | Push to remote | *"Ready to push? `git push origin ${BRANCH}`?"* | `git push origin ${BRANCH}` |
| 3.4 | Create PR on Gitea | Confirm: *"Create PR?"* | Cloud agent built-in Gitea integration. Do not call gitea-ops. Do not read a token. |

### Pre-Commit Validation (Step 3.1a) — CRITICAL for Legacy Code

**⚠️ Legacy Source Alert:** `pdfviewer/src/` is legacy code. New files are very rare.

**Commands to run:**
```bash
git diff development --name-status
git status --short
```

**Checks to perform (in order):**

1. **Check for new .js files in pdfviewer/src**
   ```bash
   git diff development --name-status | grep "A.*pdfviewer/src/.*\.js$"
   ```
   - If found → **STOP and warn**: *"❌ New .js files detected in legacy pdfviewer/src folder: [list files]. This is very rare. Confirm: Is this intentional? (Yes/No/Review)"*
     - If **Yes** → Continue to Step 3.2
     - If **No** or **Review** → Stop, let user review

2. **Check for any new files (status = A)**
   ```bash
   git status --short | grep "^A"
   ```
   - If found → **WARN and ask**: *"⚠️ New files detected: [list files]. New files are very rare in this legacy codebase. Confirm: Should these files be committed? (Yes/No/Review)"*
     - If **Yes** → Continue to Step 3.2
     - If **No** → Ask: *"Should I unstage these files? (Yes/No)"* → If yes, unstage with `git reset HEAD <file>`
     - If **Review** → Stop, let user review and run skill again

3. **If both checks pass** (or user confirmed) → Continue to Step 3.2

**GITEA_TOKEN not set?** Inform user:
```
Set as persistent environment variable:
Windows (PowerShell): [System.Environment]::SetEnvironmentVariable('GITEA_TOKEN', '<token>', 'User'); Restart VS Code
Windows (UI): Settings → System → About → Advanced system settings → Environment Variables → New User var
Do NOT paste tokens in chat/terminal.
```

**On errors:** Report error + last success stage, ask if user wants to continue

---

## Phase 4: 📋 SUMMARY — Report Result

**Success:**
```
✅ PR Created: #${PR_NUM} | ${TITLE}
   URL: https://gitea.syncfusion.com/essential-studio/ej2-pdfviewer-library/pulls/${PR_NUM}
   Branch: ${BRANCH} → development | Type: ${TYPE}
```

**Partial (stopped early):**
```
⚠️ Partial Completion
   Committed: ✅/❌  |  Pushed: ✅/❌  |  PR Created: ✅/❌
   Notes: [reason for stop]
```

**Failure:**
```
❌ Error: ${ERROR_MSG}
   Last Success: ${STAGE}
   Next: Review error, fix, retry
```

---

## Validation & Error Handling

| Scenario | Check | Action |
|----------|-------|--------|
| No changes | `git diff development --stat` | Stop: *"No changes to commit"* |
| Invalid branch | Not `EJ2-XXXXX` or `docs/*` | Offer to create properly named branch |
| **New .js files in src** | `git diff development --name-status \| grep "A.*pdfviewer/src/.*\.js"` | ⚠️ STOP & warn: *"New .js files in legacy src are very rare"* → Confirm if intentional |
| **New files detected** | `git status --short \| grep "^A"` | ⚠️ WARN: *"New files are very rare in legacy code"* → Ask user to confirm before commit |
| Commit fails | `git commit` error | Report error, ask to continue/retry |
| Push fails | `git push` error | Report error (network/auth issue) |
| PR create fails | built-in integration error | Report the error. Do not fall back to gitea-ops or ask for a token. |
| Template corrupted | Sections missing/modified | Warn: *"Template structure compromised"* |
| Gitea API fails | API error response | Report error from API |

---

## Files & References

| File | Purpose |
|------|---------|
| `.agent/pr-templates/bug.md` | Bug PR template (do not modify) |
| `.agent/pr-templates/feature.md` | Feature PR template (do not modify) |
| built-in Gitea integration | PR creation. gitea-ops is not part of this harness. |
| `docs/PRODUCT.md` | EJ2 PDF Viewer capabilities |
| `docs/ARCHITECTURE.md` | Code structure & data flow |

---

## Usage

**✅ Use this skill for:**
- *"Create a PR for my changes"*
- *"Open a pull request"*
- *"Submit changes as a PR"*
- *"Push PR to Gitea"*

**❌ Do NOT use for:**
- Implementing bug fixes (use implementation skills first)
- Modifying PR templates (CI validates structure)
- Creating PRs to non-`development` branches
- Pushing code without PR (PRs are mandatory)
- **Live preview / publish / tunnel** — the user asked to *see* the change, not to merge it. Route to [`../../workflows/deploy.md`](../../workflows/deploy.md), which calls the `deploy` skill + the platform `live-preview-tunnel` skill. The `create-pr` skill is for shipping, not previewing. If the user wants both, run `deploy` first, get their approval on the preview, then run `create-pr`.

## Harness override (wins on conflict)

This file is the `.agent` copy. Origin: `.agent/skills/create-pr/SKILL.md`.

-
- Product proof is `gulp build`, `npx karma start`, and `python .agent/bin/harness.py gate run`. `NOT RUN` is not `PASS`.
- Not of record: `npm test`, `npm run compile`, `gulp ci-test`, `gulp ci-compile`.
- Coverage DoD is harness `coverage-diff` diffLineRate ≥ 0.70. Absolute floors in older prose (23.86% / 11.89% / 28.49% / 23.94%) are informational only.
- `task.py done` needs gate evidence under `.agent/evidence/`. A user saying the log looks fine is not proof.
- Never echo `GITEA_TOKEN` or `AZDO_PAT`.
- Spec skills live under `.agent/skills/` (`spec-repair`, `spec-update`, `spec-create`, `spec-template`, `openspec-*`, `SHARED-RULES.md`).

