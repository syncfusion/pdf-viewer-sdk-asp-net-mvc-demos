---
name: root-cause-analysis
description: Intelligent root cause analysis for EJ2 PDF Viewer ASP.NET MVC Samples issues. Performs deep diagnosis of sample issues through spec-guided analysis, targeted code navigation, and lock patch plan generation with quality pre-evaluation.
---

# Root Cause Analysis Skill

You are conducting **root cause analysis** for the EJ2 PDF Viewer ASP.NET MVC Samples. Drive comprehensive issue diagnosis — analyze, identify root cause, and produce actionable patch plans.

**Workflow:** 🔍 ANALYZE → 🔍 CONFIRM → 🔍 LOCK PATCH PLAN

---

## When to Use This Skill

- Bug reproducibility is already confirmed
- You have a valid BugRecord with: `title`, `mode`, `steps_to_reproduce`, `observed`, `expected`
- You need to identify the exact root cause and generate a patch plan

**Required Inputs:**
- BugRecord with complete details (no placeholders)
- Mode confirmed: Standalone | Server-side | Unknown
- Steps to reproduce are concrete (already verified)
- Stack trace or code snippet (if programmatic bug)

---

## Root Cause Analysis (Locked Final Output)

⚠️ **Single analysis session** — Diagnosis & Patch Plan locked here. **400-line source budget** (Steps cumulative; spec reads free; searches free).

### Step 1 — Spec Foundation (No source budget cost)

| Task | Detail |
|---|---|
| **1.1** | Read `openspec/specs/INDEX.md`. Match keywords from BugRecord (title, observed, stack trace, APIs, UI elements) to module specs. |
| **1.2** | For each matched spec.md, verify three required sections: § 4 (Data Flows), § 5 (Entry Points), § 7 (Testing Checklist). **Hard stop if missing** — inform user: `"Spec incomplete for module <X>. Sections missing: <list>. Update spec before analysis."` Do NOT proceed. If present, extract flows + checklist. |
| **1.3** | Determine **trigger type**: UI action vs Programmatic (API call). If ambiguous → ask user: `"[1] UI / [2] API / [3] Both"` before proceeding. Do NOT infer. |
| **1.4** | Match bug scenario vs extracted flows: **Case 1** (exact match) → use flow; **Case 2** (multiple) → present list, user picks; **Case 3** (partial/undocumented) → ask `"Proceed from entry point + discover undocumented flow? (yes/no)"` — do NOT auto-proceed. |
| **1.5** | Lock entry point method (outermost). Print: `✅ SPEC COMPLETE — Trigger: <UI\|Programmatic> \| Entry: <method> @ <file> \| Flow: <name or partial>` |

### Step 2 — Targeted Navigation (Source budget begins)

**Search-First Rule:** Never read top-to-bottom. Always:
1. Search for symbol name (free cost)
2. Read only the function body (no sibling functions)
3. Track each uncovered function/branch

**Uncovered Tracking Log:**
```
UNCOVERED: <function_name> in <file> — <reason not in spec>
- Reason: Not documented in flow | Undocumented branch | External API call
```

### Step 3 — Intelligent Nested Navigation

Starting from the confirmed entry point, navigate the call tree using **depth-first, bug-relevant traversal**:

```
Entry Point: <entry_method>
  ├─ Handler A (most relevant to observed behavior)
  │   ├─ Sub-handler A1 (most relevant)
  │   │   └─ ... (continue until root cause found)
  │   └─ [OTHER SUB-HANDLERS: skipped unless A1 dead-end]
  └─ [OTHER HANDLERS: skipped unless A dead-end]
```

**At Each Level:**
1. **Search** the current function for calls matching bug keywords (from observed behavior)
2. **Select only the relevant branch** — ignore sibling handlers unless primary branch yields no result
3. **Read only the selected handler's body** (targeted, not full-file)
4. If branch → dead end (unrelated logic), **backtrack one level** and try next sibling
5. **Reason through each decision** — log why you selected/skipped branches

**Continue drilling until you find the exact line(s) responsible for the observed behavior.**

**Source Budget Tracking:**
- Current lines read: `___`
- Lines remaining: `___ / 400`
- **At 300 lines:** Ask user: `"Approaching budget (300/400). Continue or request source guidance?"`

---

### Step 4 — Confirm Root Cause

Once the exact file, function, and line are identified:

1. Verify the root cause aligns with the **observed behavior** from BugRecord
2. If multiple plausible root causes exist, present them to the user
3. Ask user confirmation: `"Root cause locked? (yes/no)"`
4. If **no** → return to Step 3 with guidance
5. If **yes** → Print: `✅ ROOT CAUSE CONFIRMED — <file>:<line> — <one-liner>`

---

### Step 5 — Fix Quality Pre-Evaluation

**Evaluate the proposed fix across 7 dimensions:**

| Dimension | Question | Pass ✅ | Flag ⚠️ |
|---|---|---|---|
| **Readability** | Is the fix location obvious to future readers? | Natural location, self-documenting | Obscure, requires comments |
| **Maintainability** | Does it minimize drift and special cases? | General solution, reusable pattern | One-off patch, brittle |
| **Data Flow Purity** | Does it respect documented flows? Fix root, not symptom? | Aligns with spec flow; root cause | Patches symptom; bypasses flow |
| **Side Effects** | Risk other callers, states, or modules? | Isolated change; no side effects | Affects multiple callers/states |
| **State Transitions** | Preserves entry/exit state contract? | State clean before/after | Leaves dangling state |
| **Memory Leaks** | Unbounded refs? Uncleared listeners? | No resource retention risk | Potential leak (refs/listeners/DOM) |
| **Performance** | Unnecessary compute? DOM queries? Renders? | O(1) or expected complexity | O(n) loop, DOM thrashing, redundant renders |

**Scoring:**
- ✅ **Optimal** (all 7 pass) → Proceed to Step 6
- ⚠️ **Suboptimal** (≥1 flag) → Propose better location; ask user: `"Apply optimal fix location? (yes/no)"` 
  - If **yes** → update target file/function, update assessment
  - If **no** → note trade-off, proceed with user's choice

---

### Step 6 — Lock Patch Plan Output

**All fields mandatory; no placeholders.**

```
### Diagnosis
- Mode:               Standalone | Server-side | Unknown
- Subsystem:          <name> — <file>
- Hypothesis:         <entry method> @ <file>:<line> — <what fails & why>
- Evidence:           <flag/branch/value that proves it>
- Call Chain:         <entry → ... → root> (verify continuous)

### Patch Plan ← LOCKED, applied as-is in subsequent phases
- File(s):     <exact path(s)>
- Target:      <exact function/class/region>
- Line(s):     <exact number(s)>
- Change:      <minimal description>
- Impact:      <cross-module risks/side effects>
- Quality:     ✅ Optimal | ⚠️ Suboptimal (<trade-off>)
- Diff:
  - old: <exact current code (3+ lines context)>
  + new: <exact replacement code (3+ lines context)>

### Validation
- Build:       gulp build
- Demo:        <numbered repro steps>
- Expected:    <what fixed viewer does>
- Regression:  <2–4 related scenarios to test>

### Risk
- Regression:  <description>
- Detection:   <quick check to verify no regressions>
- Rollback:    revert <file(s)>
```

**Print:**
```
✅ PATCH PLAN LOCKED — <file>:<line>
Root Cause: <one-liner>
Quality: <✅ Optimal | ⚠️ Suboptimal>
```

---

## Step 7 — Spec Update (Optional)

If undocumented areas were logged in Steps 2–6:

1. Invoke `spec-update` skill with spec file path + Uncovered Area Tracker log
2. Update scope:
   - Flags/state transitions missed in original spec
   - Undocumented flows discovered during analysis
   - Missed entry points
   - Reusable checklist items (generic only; no bug-specific details)
3. Show proposed changes → ask: `"Update spec? (yes/no)"`
   - If **no**: Print `⚪ SPEC UPDATE SKIPPED`
   - If **yes**: Apply updates. Print: `✅ SPEC UPDATED — <N> areas documented`

---

## Step 8 — Completion Summary

**Print final summary:**

```
╔════════════════════════════════════════════════════════════╗
║  Root Cause Analysis — COMPLETE                            ║
╠════════════════════════════════════════════════════════════╗
║  Root Cause: <file>:<line> — <one-liner>                  ║
║  Subsystem: <name>                                         ║
║  Entry Point: <method> @ <file>                            ║
║  Quality: <✅ Optimal | ⚠️ Suboptimal>                       ║
║  Patch Plan: Ready for implementation                      ║
║  Spec Update: <updated|skipped>                            ║
║  Source Lines Read: <N> / 400                              ║
╚════════════════════════════════════════════════════════════╝
```

**Reprint locked Patch Plan from Step 6 for reference.**

---

## Sample Categories Routing

| Sample Category | Location |
|---|---|
| Annotations | `samples/pdfviewer/annotations/` |
| Forms & Filling | `samples/pdfviewer/form-filling/` |
| Form Designer | `samples/pdfviewer/form-designer/` |
| E-signing | `samples/pdfviewer/esigning-pdf-forms/`, `samples/pdfviewer/esigning-form-designer/` |
| Digital Signatures | `samples/pdfviewer/visible-digital-signature/`, `samples/pdfviewer/invisible-digital-signature/` |
| Page Organization | `samples/pdfviewer/organize-pages/` |
| Hand-written Signatures | `samples/pdfviewer/hand-written/` |
| Custom Toolbar | `samples/pdfviewer/custom-toolbar/` |
| Custom Context Menu | `samples/pdfviewer/custom-context-menu/` |
| Document List | `samples/pdfviewer/document-list/` |
| Programmatic Operations | `samples/pdfviewer/programmatic-operations/` |
| Multi-format Viewer | `samples/pdfviewer/multi-format-viewer/` |
| Read-only Mode | `samples/pdfviewer/read-only/` |
| Right-to-Left | `samples/pdfviewer/right-to-left/` |
| Redaction | `samples/pdfviewer/redaction/` |
| Default Sample | `samples/pdfviewer/default/` |

---

## Core Constraints & Best Practices

**Sequential Execution:**
- One command at a time in terminal
- User confirms completion before next step
- Permitted: `npm install`, `npm run build` only

**Hard Rules:**
- ✅ **Single analysis session** — Only code read session; Patch Plan is sole reference
- ✅ **400-line budget** — Steps cumulative (spec/search free); ask at 300 lines
- ✅ **Search-first** — Never top-to-bottom read; search → targeted read only
- ✅ **No auto-inference** — Ambiguous trigger/data flow? Ask user; don't assume
- ✅ **Minimal scope** — Only analyze root cause; do NOT implement fix
- ✅ **No token echo** — Never print `GITEA_TOKEN` or `AZDO_PAT`

**Confirmation Gates** (user decides; stop if no):

| Gate | Action | Prompt |
|---|---|---|
| 1 | Trigger type (if ambiguous) | `"Trigger type? [1] UI / [2] API / [3] Both"` |
| 2 | Flow selection (if multiple) | `"Which flow? [1] Flow A / [2] Flow B / ..."` |
| 3 | Undocumented flow | `"Proceed from entry + discover undocumented flow? (yes/no)"` |
| 4 | Root cause confirmation | `"Root cause locked? (yes/no)"` |
| 5 | Fix quality trade-off | `"Apply optimal fix location? (yes/no)"` |
| 6 | Spec update | `"Update spec? (yes/no)"` |

---

## Key Outputs

When this skill completes, you should have:

1. ✅ Spec-guided entry point (Step 1)
2. ✅ Complete call chain from entry to root cause (Steps 2–4)
3. ✅ Exact file:line identification (Step 4)
4. ✅ Quality pre-evaluated patch plan (locked) (Steps 5–6)
5. ✅ Validation steps to verify fix (Step 6)
6. ✅ Risk assessment and rollback plan (Step 6)
7. ✅ Optional spec updates for undocumented flows (Step 7)
