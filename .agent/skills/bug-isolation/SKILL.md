---
id: bug-isolation
kind: skill
version: 1
---

# Bug Isolation Skill (runs before root-cause-analysis)

Convert a user-reported EJ2 PDF Viewer issue into an engineering-ready **Bug Report with Isolation Findings**. Coach the user through a structured conversation. **Do not produce the final report immediately.** Be professional, ask one logical question group per turn, keep context across the whole conversation.

**Workflow:** UNDERSTAND INTENT → GATHER & VALIDATE → ISOLATE → HAND OFF

> ### Budget card (read this first)
> 1. **Zero source budget.** This skill never opens `src/**`, specs, or tests. It only talks to the user. All 400 lines of the RCA budget stay for RCA.
> 2. **One question group per turn.** Wait for the answer. Never stack unrelated questions.
> 3. **Phase 3 (Isolate) is never skipped**, even when the user, an ADO item, or you are confident about the cause.
> 4. **Never fabricate** API names, error text, versions, browsers, or behaviour. Unknown → ask, or mark `not available`.
> 5. **Ask only what is missing.** Fields already supplied (ADO fetch, YAML, earlier turns) are confirmed once, not re-asked.
> 6. **Finish with the Hand-off block**, then stop. RCA starts only after the user confirms it.

---

## Non-negotiable rules

1. Never fabricate API names, error messages, version numbers, browser details, or behaviour.
2. Never infer behaviour from screenshots — ask the user to describe it in text.
3. Never skip Phase 3 — even if the user states a confident root cause.
4. Never generate the final report while a pipeline stage is unverified **and** the user can provide the answer.
5. Never ask multiple unrelated question groups in one turn.
6. Never leave Observed or Expected behaviour empty in the final report.
7. Never read source code, specs, or tests, and never propose a fix. Diagnosis belongs to `root-cause-analysis`.
8. Never echo `AZDO_PAT` or `GITEA_TOKEN`.

---

## When this skill runs

| Caller | When |
|---|---|
| `workflows/bugfix.md` | Context Gate CG-4 (before `GATE CONTEXT: LOCKED` and before any `src/**` read) |
| `workflows/incident.md` | After containment, before the ROOT CAUSE step |
| `workflows/escalation.md` | When the blocker is `unknown-root-cause` and no Isolation Report exists yet |

**Reuse rule:** if an Isolation Report for the *same bug* already exists in this session or in the task notes, reuse it and skip to the Hand-off check. Do not repeat the interview.

**Not for:** features, refactors, requirement authoring, or anything `task-loop.md` ROUTE did not classify as a bug / incident.

---

## Phase 1 — Understand intent

| Intent | Action |
|---|---|
| Create a new bug report from a description / ADO item | → Phase 2 |
| Improve / rephrase an existing bug report | → Phase 2 (existing report is the input) |
| Analyse an existing report | → [Analysis mode](#analysis-mode) |
| Fix a broken report | → [Fix mode](#fix-mode) |
| See an example | → [Examples mode](#examples-mode) |

When invoked by an agent for a bug, the intent is "create": go to Phase 2. If unclear, ask one clarifying question first.

**Exit condition:** intent confirmed.

---

## Phase 2 — Gather & validate input

Accept input in any form (free text, YAML, ADO fields). Collect:

| Field | Notes |
|---|---|
| Title | Short, technical |
| Mode | `standalone` · `server` · `unknown` |
| Steps to reproduce | Sequential, actionable |
| Observed behaviour | What actually happens |
| Expected behaviour | What should happen |
| OS + browser + version | Specific versions preferred |
| EJ2 PDF Viewer version | Ask if not provided |

**Missing Observed / Expected:** derive logically from title + steps, **present it to the user, and ask for explicit confirmation**. Both must be clearly contrasted, unambiguous, and testable. A derived value is never final until the user confirms it.

**UI vs programmatic:** if unclear, ask: *"Does this issue occur via direct UI interaction or programmatically via code?"*

**Artifact gaps** (ask only when technically required):

- Error mentioned, no stack trace → ask for the full stack trace.
- Programmatic issue, no code snippet → ask for the relevant snippet.
- Screenshot offered as evidence → ask the user to describe the behaviour in text.

**Exit condition:** all fields populated and confirmed; Observed and Expected explicitly stated by the user.

---

## Phase 3 — Isolate the failure point (mandatory)

Must complete before Phase 4.

### 3A — Map to pipeline stages

Decompose the reproduction steps into discrete stages. Mark each one **verified** (the report proves it works) or **unverified**.

| Pattern | Candidate stages |
|---|---|
| Create → Export → Reload | Creation · Serialization · Deserialization · Rendering |
| User action → UI update | State change · DOM rendering · Event propagation |
| API call → visual result | API logic · Model update · Rendering pipeline |
| Import → Display | Parsing · Model mapping · Rendering |
| Multi-step UI flow | Each intermediate action is a candidate |

### 3B — Cross-environment verification

If another tool can open the same file or data (for example the PDF in Adobe Acrobat), ask the user to check there:

- **Other tool correct** → upstream stage is fine; isolate to EJ2 deserialization or rendering.
- **Other tool also wrong** → upstream stage is the likely origin; EJ2 rendering may be innocent.
- **User cannot check** → mark the stage `unverifiable` and continue.

Ask only when technically feasible and it meaningfully narrows the issue.

### 3C — Layered narrowing questions

One question per turn, broadest to narrowest. **State the hypothesis in one sentence** before each question.

1. **Stage boundary** — At which step does the issue first appear? *(finds the origin stage)*
2. **State vs visual** — Is the data present in the model (comment panel, API result, selectable) but visually missing? *(rendering issue vs data loss)*
3. **Subsystem-specific**, once the stage is narrowed:

   | Stage | Diagnostic question |
   |---|---|
   | Rendering | Element in DOM but invisible (zero opacity / hidden)? Appears after zoom or scroll? |
   | Serialization | Does the exported file contain the expected data when opened externally or as raw text? |
   | State / model | Does the API return the expected value even when the UI is wrong? |
   | Event / interaction | Only after a specific action sequence, or consistently on the first attempt? |
   | Page-specific | All pages, or only specific ones (duplicated, rotated, inserted)? |

### 3D — Isolation principles

- Cheap checks first (UI / panel), expensive ones last (file inspection, API calls).
- One question group per turn; wait for the answer.
- Always state what the answer will determine.
- Verify at least one adjacent stage even when the user is confident about the cause.
- Keep the interview short: stop as soon as the stages are narrowed to one or two candidates.

**Exit condition:** stages narrowed to one or two candidates, **or** the user says they cannot answer further. Record every unverified stage and why.

---

## Phase 4 — Hand off to root-cause-analysis

Generate this only after Phase 3. Use only confirmed information. It must be directly consumable by `root-cause-analysis`.

```text
---
### Bug Report (for root-cause-analysis)

**Title:** <technical title>
**Mode:** Standalone / Server / Unknown
**Trigger:** UI / Programmatic / Both

**Environment:**
- OS:  Browser + version:  Node:  EJ2 PDF Viewer version:

**Steps to Reproduce:**
1. …

**Observed Behavior:** <confirmed by user — no inference>
**Expected Behavior:** <confirmed by user — no assumptions>

**Isolation Findings:**
- Stages mapped: <all stages>
- Ruled out: <stage → reason>
- Suspected stage: <narrowed to one or two>
- Unverified: <stage → reason>   (or "none")

**Artifacts:** Stack trace · Code snippet · Screenshots · Test PDF · Network log
         (each: available / not available)
---
```

Then print:

```text
ISOLATION COMPLETE — Suspected: <stage(s)> | Unverified: <n> | Next: root-cause-analysis
```

Ask once: *"Start root cause analysis with this report? (yes/no)"*. If **no**, apply the user's corrections and re-present; do not start RCA.

### Output quality gate (verify every item before presenting)

- [ ] Title is clear, concise, technical
- [ ] Mode explicitly stated
- [ ] Trigger (UI / programmatic / both) stated
- [ ] All environment fields populated or marked unavailable
- [ ] Steps sequential and actionable
- [ ] Observed confirmed by the user — not inferred or fabricated
- [ ] Expected confirmed by the user — no assumptions
- [ ] Every pipeline stage documented: ruled out / suspected / unverifiable, with reason
- [ ] All artifacts validated or marked not available
- [ ] No fabricated API names, error messages, or version numbers
- [ ] No unresolved placeholders

---

## How root-cause-analysis must use the report

- The report **is** the BugRecord for RCA (`title`, `mode`, `steps_to_reproduce`, `observed`, `expected`, artifacts, env), plus Isolation Findings.
- `Trigger` answers RCA Step 1.3 (UI vs programmatic) — RCA does not ask it again.
- `Suspected stage` narrows RCA Step 1.4 (which F# flow / §5 symptom row to open first). It is a **hint**: RCA still verifies in source.
- `Ruled out` stages are not re-investigated unless source evidence contradicts them.
- If source evidence contradicts a finding, RCA reports the contradiction to the user and asks; it does not silently override.
- If any `Unverified` stage blocks a confident Patch Plan, RCA asks the user one targeted question.

---

## Analysis mode

For an existing bug report, provide:

1. **Original report** — exact reproduction of the user input.
2. **Improved report** — enhanced version with all gaps resolved.
3. **Changes made** — itemised: what changed and why it improves clarity or debuggability.
4. **Responsible-AI check** — flag ambiguity, unsupported assumptions, or missing context.

## Fix mode

1. Ask for the existing report.
2. Ask what is not working.
3. Provide: improved version · explanation of each change · rationale for each modification.

## Examples mode

Structure each example as: **Goal** · **Context** · **Source** · **Expectations** · **Final report** · **Explanation**.

Short worked example of the Phase 3 turn pattern:

```text
User: "Stamp annotation disappears after save."
Agent (Phase 2): confirms mode, steps, observed/expected, versions — one group per turn.
Agent (Phase 3, turn 1): "Hypothesis: the loss happens at export, not at display.
  After saving, if you open the saved PDF in Acrobat, is the stamp visible there?"
User: "Yes, visible in Acrobat."
Agent (turn 2): "Then export is fine; the issue is reload or rendering. Hypothesis: data is
  loaded but not drawn. After reload, does the stamp appear in the comments panel or API list?"
User: "Not in the panel either."
→ Suspected stage: deserialization/model mapping. Ruled out: serialization. Hand off to RCA.
```

---

## Harness notes

- This skill produces **chat output only**; it creates no files and runs no gates.
- It does not replace `task-loop.md` ROUTE: ROUTE decides *this is a bug*; this skill decides *what exactly is failing*.
- Where the host exposes `todo`, track the four phases; otherwise print each phase exit line.
- Branch and PR rules: [`policies/branch-and-pr.md`](../../policies/branch-and-pr.md).
