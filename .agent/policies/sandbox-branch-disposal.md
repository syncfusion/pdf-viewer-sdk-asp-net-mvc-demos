---
id: sandbox-branch-disposal
kind: policy
version: 1
appliesTo: [all]
severity: blocking
enforcedBy: [create-pr, bugfix, feature, refactor, test-backfill, task-loop]
---

# Policy: Sandbox Branch Disposal (mandatory)

A session may be handed a temporary **sandbox branch** (for example `bold-create/<id>-<slug>`,
`feat/cs-<id>`) to run and test code. Once the work has moved to the real working branch
(`EJ2-<ID>-<Name>`, the branch the PR is raised from), the sandbox branch has no purpose and
must be disposed of. Leaving it behind pollutes the repository.

---

## 1. The rule

> **When a sandbox branch has served its purpose, delete it — locally and on the remote — before the session ends.**

Disposal is mandatory, not optional, and applies to every task in `ej2-pdfviewer-library`.
This is the user's standing order for rule 5 of [`branch-and-pr`](branch-and-pr.md); no
per-session confirmation is needed for a branch that meets section 2.

---

## 2. What counts as a disposable sandbox branch

A branch may be deleted only if **all** of these hold:

1. It is a temporary branch **this session was given or created** for running/testing code.
2. It is **not** the working branch the PR is raised from, and **not** a base or protected branch
   (`development`, `master`, `release/*`, `hotfix/*`, or the PR's base).
3. Its work is **already on the working branch**: every commit is reachable from the working
   branch (or it has no unique commits). Proven with:

```text
git rev-list --count <working-branch>..<sandbox-branch>   # must print 0
```

4. The working branch has been **pushed** (`git ls-remote --heads origin <working-branch>` shows it).

If check 3 prints a number above 0, there is unmerged work: **stop and ask the user** — do not
delete, and do not cherry-pick on your own.

---

## 3. Procedure (run at CLOSE, after the last push)

1. Move to the working branch: `git checkout <working-branch>` (a branch cannot delete itself).
2. Run the checks in section 2 and print their output.
3. Delete locally: `git branch -d <sandbox-branch>`
   (`-d` refuses unmerged work. Do not use `-D`.)
4. If the sandbox branch was pushed, delete the remote copy:
   `git push origin --delete <sandbox-branch>`
5. Confirm: `git branch --list <sandbox-branch>` is empty, and
   `git ls-remote --heads origin <sandbox-branch>` prints nothing.
6. Report in the final summary: `Sandbox branch <name>: disposed (local + remote)`.

If the host will not let the session leave the sandbox branch (the checkout is pinned), say so in
the summary and ask the user to delete it. Never leave it silently.

---

## 4. Early disposal

A sandbox branch created only for a throwaway experiment (a repro, a spike, a trial gate run)
is disposed as soon as that experiment ends, not at session close.

---

## 5. Forbidden

- Deleting the working branch, a base/protected branch, or any branch this session did not create or
  receive as its own sandbox branch. Other people's `bold-create/*`, `feat/*` and `EJ2-*` branches
  are never touched, even if they look stale. List them for the user instead.
- `git branch -D` or `git push --force` to get around the unmerged-work check.
- Deleting before the working branch is pushed.
- Reporting disposal that was not verified by section 3 step 5.

---

## 6. Why

Each abandoned sandbox branch fragments review, hides the real branch, and accumulates in the
remote branch list. One task should leave exactly one branch behind: the working branch of its PR.
