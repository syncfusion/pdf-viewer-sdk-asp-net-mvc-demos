---
id: dependency-upgrade
kind: workflow
version: 1
appliesTo: [all]
requires: [definition-of-done]
binding: [autonomy-boundary, never-weaken, context-before-source]
invokes: [root-cause-analyzer]
---

# dependency-upgrade â€” package or framework version change

Risk-gated: manifest files are on `requiresHumanApproval`, so this workflow ends at a
human regardless of gate status. A dependency change is never local.

## 🚦 Context Gate (runs first — no `Views/PdfViewer/**` and `Controllers/PdfViewer/**` until it passes)

Policy: [`context-before-source`](../policies/context-before-source.md). Print each gate line as it passes. Until `GATE CONTEXT: LOCKED`, do **not** open, search or list `Views/PdfViewer/**` and `Controllers/PdfViewer/**`, and do **not** run `npm install` or `gulp`.

**CLI (enforced):** `python .agent/bin/harness.py context start dependency-upgrade --task <T-id>` (prints this workflow + references), then `context pass <GATE> --task <T-id> --evidence "..."` for each gate (SPEC needs a real `leaf-v3` `spec.md`; the user-reply gate needs `--user-confirmed "<their reply>"`). `context check --task <T-id>` must print `CONTEXT READY` before any `Views/PdfViewer/**` and `Controllers/PdfViewer/**` access; `task.py done` refuses otherwise.

1. **CG-0 ORIENT** — `task.py status`, `harness.py doctor`, `git branch --show-current`, `PROJECT-STATE.md`. Another task `active` (maxActive 1) → **ask the user** (finish / block / park); never block it yourself. Print `GATE ORIENT: ok`.
2. **CG-1 ROUTE** — fetch the work item, read its TYPE, classify per `task-loop.md` §1. Print `ROUTED: <type> → workflows/<type>.md | ADO: <id|none> | Task: <id>`.
3. **CG-2 REQUIREMENT** — capture the ask verbatim (what, why, expected, mode, samples); missing fields → ask one at a time. Print `GATE REQUIREMENT: captured`.
4. **CG-3 SPEC** — `openspec/specs/INDEX.md` → one `leaf-v3` leaf (legacy → `spec-repair` that one path; missing → `spec-create`); read its §3 R#, §4 F#, §5, §7, §9 and `.agent/docs/ARCHITECTURE.md`. Quote expected behaviour into task notes. Print `GATE SPEC: leaf-v3 | <path>`.
5. **CG-4 SCOPE** — state from/to versions and the breaking-change notes read from release docs; get the user's `yes`. Print `GATE SCOPE: confirmed`.
6. **CG-5 GOAL LOCK** — print the Context Pack: goal, from/to versions, changelog findings, packages in scope, out-of-scope. Print `GATE CONTEXT: LOCKED`.

---

## 1. CLASSIFY

| Class | Response |
|---|---|
| **Patch, security** | highest priority; usually mechanical |
| **Patch / minor, routine** | batch these; do not spend a task each |
| **Major** | its own task, with a migration plan |
| **Framework version** | its own task, plus a `milestone` â€” this is a project event |
| **New dependency** | **lane-3 decision, park it** â€” see below |

## 2. NEW DEPENDENCIES ARE A HUMAN DECISION

Adding a dependency is a durable commitment. Park it with an analysis covering:
what it does, why the platform or an existing dependency cannot, **its licence**,
maintenance signals, transitive weight, and the cost of removing it later.

Licence is the part agents skip and legal cares about most.

## 3. READ THE CHANGELOG â€” do not infer

Read the release notes and migration guide for **every** intervening version, not
just the target. Record breaking changes affecting this codebase in `## Log`.

An agent inferring a migration from the new API surface will miss behavioural changes
entirely, and those are the ones that reach production.

## 4. UPGRADE

- **Matched sets move together.** Syncfusion packages, Angular packages, the .NET SDK
  and its analyzers â€” a partial upgrade produces failures that look like application
  bugs. The `version-consistency` gate enforces this.
- One dependency (or one matched set) per commit
- Update lock files in the same commit

## 5. VERIFY â€” the full suite, not the diff

The exception to diff-scoped verification. A dependency change can affect any code
path, so scope is `full`:

```bash
python .agent/bin/harness.py gate run --lane all --scope full
```

Also check: no new CVEs introduced, no new analyzer warnings, no bundle-size or
performance regression, no deprecation warnings left unaddressed.

## 6. RE-LOCK

`harness.py lock` â€” tool versions changed, so the lock must be regenerated. Then
`harness.py doctor` to confirm the fingerprint is consistent.

## Definition of done

- [ ] Changelogs read for every intervening version, breaking changes recorded
- [ ] Matched sets upgraded together
- [ ] **Full-scope** gates pass, not diff-scoped
- [ ] No new CVEs, warnings, or budget regressions
- [ ] `harness.lock` regenerated
- [ ] New dependencies approved by a named human, with licence recorded
