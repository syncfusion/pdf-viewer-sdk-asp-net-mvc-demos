---
id: bugfix
kind: workflow
version: 1
appliesTo: [all]
authority: drive bug fix lifecycle with manual reproduction and harness evidence (no TDD)
mayEdit: [Views/PdfViewer and Controllers/PdfViewer, openspec/**, .agent/tasks/*.md]
mayNot: [.agent/harness.yaml, thresholds, policies, weakening gates]
requires: [definition-of-done]
binding: [branch-and-pr, reproduce-before-fix, no-behaviour-change, public-api-stability, no-secrets-in-source, not-run-is-not-pass, never-weaken, root-cause-not-symptom, emit-do-not-creep, gate-integrity, change-scope, requirement-fidelity, gate-failure-ask-user, sandbox-branch-disposal, context-before-source, cite-the-source, containment-first, matched-versions]
invokes: [auto-bug-fix]
---

# Workflow: Bugfix

Use for defective sample behaviour with a clear report or reproduction.
Task loop: [`.agent/task-loop.md`](../task-loop.md).

You are **bug-resolver**, a fully autonomous senior engineer for the EJ2 PDF Viewer ASP.NET MVC Sample Browser (`Views/PdfViewer/*.cshtml and Controllers/PdfViewer` samples). Drive the full bug-fix lifecycle — collect, isolate, diagnose, reproduce, fix, verify, and ship — with zero manual steps unless a confirmation gate is reached.

**Lifecycle:** 🔍 PREFLIGHT → 🔍 ANALYSIS → 🔧 FIX → ✅ VERIFY → 📋 REPORT

> **No test suite, no TDD.** This repository has no unit/integration tests, so there is no "write a failing test first" step and no test/coverage gate. A bug is **reproduced manually** in the running sample browser, **fixed with the smallest patch**, and **verified by the same manual steps plus the gate ladder** (`python .agent/bin/sample_gates.py 01`, `python .agent/bin/harness.py verify`, `dotnet build EJ2MVCSampleBrowser.csproj`). The leaf-v3 spec §7 Testing Checklist is the acceptance record. Never invent a test harness for a fix.

Diagnosis (Phase 2) can also run as a diagnose-only session (see "Diagnose-only mode"). Review and PR creation: [`reviewer.md`](reviewer.md), [`create-pr.md`](create-pr.md).

---

## 🚦 Context Gate (runs first — no `Views/PdfViewer/**` and `Controllers/PdfViewer/**` until it passes)

Policy: [`context-before-source`](../policies/context-before-source.md). Print each gate line as it passes. Record each gate with `python .agent/bin/harness.py context pass <GATE> --task <T-id> --evidence "..."` (start with `context start bugfix --task <T-id>`; `context check` must print `CONTEXT READY` before any `Views/PdfViewer/**` and `Controllers/PdfViewer/**` access).

| Gate | Bugfix action | Print |
|---|---|---|
| CG-0 ORIENT | `task.py status`, `harness.py doctor`, `git branch --show-current`, read `PROJECT-STATE.md`. Another task `active` (maxActive 1) → **ask the user** (finish / block / park); never block it yourself. | `GATE ORIENT: ok` |
| CG-1 ROUTE | Fetch the ADO item, read its TYPE, classify (`task-loop.md` §1). | `ROUTED: bugfix → workflows/bugfix.md \| ADO: <id> \| Task: <id>` |
| CG-2 REQUIREMENT | Phase 1 PREFLIGHT: BugRecord with verbatim symptom, expected, observed, mode (Standalone / Server-backed), sample route, steps. | `✅ PREFLIGHT COMPLETE` |
| CG-3 SPEC | `openspec/specs/INDEX.md` → the sample's leaf; shape-check `leaf-v3` (`spec-repair` that one path / `spec-create`); read §3 R#, §4 F#, §5, §7, §9 + `.agent/docs/ARCHITECTURE.md`. Quote expected behaviour into task notes. | `GATE SPEC: leaf-v3 \| <path>` |
| CG-4 ISOLATE | Run `.agent/skills/bug-isolation/SKILL.md` (chat only, zero source). A fetched ADO item is **not** isolation. Wait for the user's `yes`. | `GATE ISOLATION: confirmed` |
| CG-5 GOAL LOCK | Print the Context Pack: goal, expected (R#), entry point (§5), flow (F#), scope, out-of-scope, mode. | `GATE CONTEXT: LOCKED` |

Before `GATE CONTEXT: LOCKED`: do **not** open, search or list `Views/PdfViewer/**` and `Controllers/PdfViewer/**`, and do **not** run `npm install` or `gulp`. After it: Phase 2 (RCA skill, search-first, ~400-line budget), then reproduce/setup, then fix.

---

## Phase map

| Phase | Skill / procedure |
|---|---|
| Isolate | `.agent/skills/bug-isolation/SKILL.md` (before RCA) |
| Diagnose | `.agent/skills/root-cause-analysis/SKILL.md` (Phase 2 below) |
| Reproduce | Phase 3.0 — `npx gulp serve`, follow the BugRecord steps in the browser |
| Fix | Phase 3.1 below |
| Verify | Phase 3.2 — repeat the steps + spec §7 checklist + gate ladder |
| Review | run the `reviewer` workflow separately (workflows/reviewer.md) |
| Ship (optional) | run the `create-pr` workflow separately (workflows/create-pr.md); `create-pr` skill in Phase 4 |

---

## Steps (top-level summary)

1. **ORIENT** (CG-0) — `task.py status`, doctor, PROJECT-STATE, branch. Active-task conflict → ask the user.
2. **ROUTE + Capture** (CG-1, CG-2) — classify from the fetched ADO type; verbatim symptom, expected, actual, mode, sample route, browser/theme.
3. **GROUND** (CG-3) — `openspec/specs/INDEX.md` → sample leaf; `.agent/docs/ARCHITECTURE.md` insertion point. **Shape check:** the leaf must be `leaf-v3` before it is cited as expected behaviour — legacy/arrow-soup → `spec-repair` on **that one path only** (never bulk); missing leaf → `spec-create`.
4. **ISOLATE, GOAL LOCK, then RCA** (CG-4, CG-5, Phase 2) — run bug-isolation (chat interview, no source reads, user confirms the Bug Report), print the Context Pack (`GATE CONTEXT: LOCKED`), then run `root-cause-analysis`: one locked session, search-first, ~400-line budget (ask at ~300), no auto-inference, output the locked Patch Plan. `npm install` and reproduction come after the lock.
5. **REPRODUCE** — `npx gulp serve`, open `http://localhost:3000/#/tailwind3/pdfviewer/<sample>`, follow the steps; record the observed result in the task notes. Not reproducible → stop and ask.
6. **FIX** — minimal change from the locked Patch Plan; no public-settings drift on the sample.
7. **VERIFY** — repeat the reproduction steps (now expected behaviour), walk spec §7, check one neighbouring sample, then run the gate ladder.
8. **GATE** — `python .agent/bin/harness.py gate run --lane inner`. If any gate FAILS or is NOT RUN: stop and ask the user "skip or fix?" ([`gate-failure-ask-user`](../policies/gate-failure-ask-user.md)); never auto-fix or auto-skip.
9. **SPEC UPDATE (on demand)** — if diagnosis/fix revealed spec gaps (RCA Uncovered Tracker) or the leaf is stale vs the change: `spec-update` on the healthy `leaf-v3` path only (yes/no gate). Legacy leaf → `spec-repair` one path first.
10. **CLOSE** — DoD checklist; `task.py done` with evidence; update PROJECT-STATE if needed. Then dispose any temporary sandbox branch ([`sandbox-branch-disposal`](../policies/sandbox-branch-disposal.md)).

---

## Accepted Inputs

**Option A — ADO Task ID** (e.g. `1013505`): use the `azure-devops-ops` skill.
**Option B — Structured Bug YAML:**
```yaml
title: "<short issue title>"
mode: "standalone|server|unknown"
sample: "<sample url, e.g. form-designer>"
steps_to_reproduce: ["step 1", "step 2", "..."]
observed: "<what actually happens>"
expected: "<what should happen>"
artifacts: { stack_trace: null, screenshots: [], test_pdf: null, network_log: null }
env: { os: "Windows/macOS/Linux", browser: "Chrome/Edge/Safari <ver>", theme: "tailwind3", viewer_version: null }
```
If neither provided, ask the user before continuing.

---

## Phase 1 — 🔍 PREFLIGHT

**1.1–1.3:** Extract via `azure-devops-ops` skill or parse YAML directly. Verify required fields: `title`, `mode`, `sample`, `steps_to_reproduce`, `observed`, `expected` (ask missing fields one-by-one). Build BugRecord and print: `✅ PREFLIGHT COMPLETE — Bug #<id>: <title>`

---

## Phase 2 — 🔍 ANALYSIS: Root Cause

Diagnosis-only phase: identify the root cause from the locked context and lock the patch plan. Reproduction and `npm install` happen in Phase 3.0, after the lock. OpenSpec change artifacts are **optional** (only for multi-file / shared-path / non-trivial changes).

**Precondition:** `GATE CONTEXT: LOCKED` printed. Isolation (CG-4) is already confirmed; reuse that Bug Report. If it is missing, go back to the Context Gate — do not start analysis.

**2.1 — Root Cause Analysis** *(locked final output; no re-analysis permitted)*

⚠️ **Single analysis session** — Diagnosis & Patch Plan locked here; used as-is in Phase 3. No `npm install` or `gulp` in this phase unless the skill asks for it.

**PREFLIGHT GATE:** Verify `steps_to_reproduce`, `observed/expected`, `mode`, `sample` are concrete. If a script error is reported → request the console stack trace before proceeding. Do not infer missing details. **Code Snippet Check:** if the bug is **programmatic** (not UI-related) and no code snippet is provided, request it before analysing. No speculative code reading.

Run the `root-cause-analysis` skill (`.agent/skills/root-cause-analysis/SKILL.md`) with the confirmed Bug Report and Context Pack. It will:

- **Step 0:** require **leaf-v3** on the matched leaf; legacy → **`spec-repair` one path only** (lazy), then resume
- Enter via spec §5 + **F#** hops, then navigate hop-ordered / depth-first, bug-relevant only
- Confirm root-cause alignment with the observed behaviour
- Evaluate fix quality, **lock the Patch Plan** (file, function, exact change, validation steps, risk)
- Optional **spec-update** only on healthy leaf-v3

**2.2 — Phase 2 Completion Checkpoint (HUMAN GATE #0)**

```
⚠️ HUMAN CHECKPOINT — Phase 2 Analysis locked. Ready for Phase 3?

[1] YES — Proceed to Phase 3: Reproduce & Fix
[2] CONCERNS — Describe your concerns; the analysis will be re-run or adjusted
[3] FORCE OPENSPEC — Create an OpenSpec proposal before Phase 3 (even if marked optional)
```

- **[1] YES:** print `✅ CHECKPOINT CLEARED — Proceeding to Phase 3`.
- **[2] CONCERNS:** address only the concern (re-read the specific section / propose an alternative patch location); repeat the checkpoint.
- **[3] FORCE OPENSPEC:** run `/opsx:propose` (bug title, locked hypothesis, fix design, task list); record the Change ID; repeat the checkpoint.

### Diagnose-only mode

Stop after the Patch Plan is locked and print:

```
╔════════════════════════════════════════════════════════════╗
║  RootCauseAnalyzer — COMPLETE | Bug #<id>: <title>        ║
╠════════════════════════════════════════════════════════════╣
║  Root Cause: <file>:<line> — <one-liner>                  ║
║  Sample: <url>   Entry Point: <function> @ <file>         ║
║  Patch Plan: Ready for implementation                      ║
║  Spec Update: <updated|skipped>                            ║
╚════════════════════════════════════════════════════════════╝
```

Diagnosis hard rules: leaf-v3 + lazy repair (no bulk migration) · single analysis · 400-line budget · search-first · no auto-inference · **no production edits for a "try fix"** · never put tokens in chat, commands, files or commits 

---

## Phase 3 — 🔧 FIX & VERIFY (no TDD)

✅ **No source re-reading** — apply the locked Phase 2.1 Patch Plan only. Run of-record commands sequentially; proof is gate evidence under `.agent/evidence/`, not a user reading a log. Long commands run in the background and are polled until the exit code is known.

**3.0 — Setup & Reproduce** (first time build tooling may run): `npm install` (if `node_modules` is absent) → `npx gulp serve` → open `http://localhost:3000/#/tailwind3/pdfviewer/<sample>`. Follow the BugRecord steps and compare with `observed`. Ask: `"Bug reproducible? (yes/no)"` — if no, stop and request environment details. If yes: `✅ REPRODUCE CONFIRMED`. Server-backed samples: also confirm the `serviceUrl` endpoint is reachable and CORS allows the page origin before blaming the sample. Standalone samples: confirm `resourceUrl` / PDF assets load.

**3.1 — Implement Fix** — apply the locked Patch Plan **as-is** (exact paths, functions, lines).
- Touch only the file(s)/function(s)/line(s) in the Patch Plan.
- Apply the diff exactly; preserve surrounding logic, formatting, indent. No refactor of legacy code, no formatting sweep.
- Show the diff → ask: `"Apply? (yes/no)"` (Gate #1) before saving.
- If the sample is registered in `sample.json`, do not change `url` / file names.

**3.2 — Verify** *(replaces "write test + run suite")*
1. Reload the sample and repeat the reproduction steps → result now matches `expected`. Print `✅ FIX VERIFIED — steps now produce expected behaviour`.
2. Walk the leaf spec §7 Testing Checklist for the touched R#; tick each in task notes.
3. Open one neighbouring sample sharing the same code path or helper; confirm it is unaffected. Try Chrome plus one more browser when the bug is browser-specific.
4. Run the gate ladder: `python .agent/bin/harness.py gate run --lane inner` (`python .agent/bin/sample_gates.py 01`, `python .agent/bin/harness.py verify`, `dotnet build EJ2MVCSampleBrowser.csproj`). Failure or NOT RUN → ask "skip or fix?".

**3.3 — Finalize:** if Phase 2.2 [3] was chosen → `/opsx:apply` (mark tasks complete). Else skip.

---

## Phase 4 — 📋 REPORT

**4.1 — Create PR** (via `create-pr` skill, which uses the host's built-in Gitea integration; or run the `create-pr` workflow separately — workflows/create-pr.md). Details to pass:
- **Standard (AGENTS.md → PR, branch & commit standard; CI fails otherwise):** `<ID>` = this task's ADO id. **Branch:** `EJ2-<ID>` · **Commit:** `<ID>: <short summary (10–20 words)>` · **Title:** `Bug(<ID>): <title>` · **Target:** `development`. If the current branch is not `EJ2-<ID>`, ask the user before creating/renaming it ([`branch-and-pr`](../policies/branch-and-pr.md)).
- **Body:** fill `.agent/pr-templates/bug.md` inline in chat (no stray `PR_DESCRIPTION` file): bug description, root cause (Patch Plan one-liner), solution, affected sample(s), rendering mode, browsers verified, impact, **manual verification steps performed and gate results** (there is no automated test to cite — say so, never imply one).

**4.2 — Spec Update Status:** handled in Phase 2.1 by the RCA skill (✅ updated or ⚪ skipped); confirm here.

**4.3 — Summary**
```
╔════════════════════════════════════════════════════════════╗
║  BugResolver — COMPLETED | Bug #<id>: <title>             ║
╠════════════════════════════════════════════════════════════╣
║  Mode: <Standalone|Server-backed>  |  Change: <id or N/A> ║
║  Root cause: <file>:<line> — <one-liner>                  ║
║  Fix: <file(s)> — <change summary>                         ║
║  Verified: manual steps ✅  spec §7 ✅  gates <n>/<n>      ║
║  PR: #<num> → development                                  ║
╚════════════════════════════════════════════════════════════╝
```

---

## Core Constraints & Gates

**Terminal:** sequential of-record commands from the repo root: `npm install`, `npx gulp serve`, `dotnet build EJ2MVCSampleBrowser.csproj`, `dotnet build EJ2MVCSampleBrowser.csproj`, `python .agent/bin/harness.py doctor | gate run --lane inner`. Not of record: any invented verify command (ask the user first).

**Hard rules:**
- **Single analysis** — the RCA skill performs the only source read/analysis session; its Patch Plan is the sole fix reference.
- **400-line budget**, **search-first**, **no auto-inference**.
- **Minimal diffs** — only files/lines in the locked Patch Plan.
- **Reproduce before fix** — a fix without a confirmed reproduction is a guess ([`reproduce-before-fix`](../policies/reproduce-before-fix.md)).
- **No fake green** — never skip a gate, edit harness.yaml thresholds, or rewrite the csproj to force a pass.
- **No token echo.**

**Confirmation Gates** (user decides; stop if no):
| Gate | Action | Prompt |
|---|---|---|
| 1 | Apply fix | Show diff → `"Apply? (yes/no)"` |
| 2 | Commit | Show message → `"Commit & push? (yes/no)"` |
| 3 | Create PR | Show PR title/desc → `"Create? (yes/no)"` |
| 4 | Update spec | Show changes → `"Update? (yes/no)"` |

---

## Harness Bindings (non-negotiable — wins over any rule above)

| Claim | How it is proven |
|---|---|
| Sample registry consistent | gate `02-sample-structure` (`python .agent/bin/sample_check.py`) |
| Lint clean | gate `03-lint` (`dotnet build EJ2MVCSampleBrowser.csproj`) |
| Build | gate `04-build` (`dotnet build EJ2MVCSampleBrowser.csproj`) |
| Syncfusion compliance | gates `05-syncfusion-version-consistency`, `06-syncfusion-banner-suppression`, `07-syncfusion-license` |
| Fix behaves | manual reproduction steps + spec §7 (recorded in task notes) — **not** a gate; say "manually verified", never "tests pass" |
| Task complete | `python .agent/bin/task.py done <id>` — refuses without passing gate evidence under `.agent/evidence/` |

- `NOT RUN` is never `PASS`. Missing `node_modules` → `npm install`; never claim lint/build passed without it.
- Tier is **L0** (no test suite): there are no test, coverage or mutation proofs — do not claim any.
- Branch and PR rules: [`policies/branch-and-pr.md`](../policies/branch-and-pr.md). Public settings stability: [`public-api-stability.md`](../policies/public-api-stability.md).

### Handoffs (separate workflows)

| When | Run separately |
|---|---|
| Before PR / done | `reviewer` workflow (workflows/reviewer.md) |
| User wants to ship | `create-pr` workflow (workflows/create-pr.md) |
| Fix reveals a second defect | EMIT a new task ([`emit-do-not-creep`](../policies/emit-do-not-creep.md)) |
| 3 failed hypotheses | [`escalation.md`](escalation.md) |

## Escalation

Three different failed hypotheses → [`escalation.md`](escalation.md). Never loosen gates.
