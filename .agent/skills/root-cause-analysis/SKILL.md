---
id: root-cause-analysis
kind: skill
version: 1
---

# Root Cause Analysis Skill

> ### Budget card (read this first — it is enough to stay inside budget)
> 1. **Spec first, free:** `openspec/specs/INDEX.md` → one leaf. Shape-check it (Step 0). Read only §4 F#, §5, §7 (+ skim §3, §9). Do **not** read other leaves.
> 2. **Search before read, always.** Locate the symbol, read only that function body. Never open a file top-to-bottom.
> 3. **Budget:** ~400 source lines total; ask the user at ~300. Searches and spec reads are free.
> 4. **Follow the F# hop order** from §4; log skipped branches as `UNCOVERED:`; stop at the first line that explains observed vs expected.
> 5. **One locked session.** Output the Patch Plan once. No re-analysis, no "while I'm here" reading.
> 6. **Ambiguous trigger/flow → ask the user.** Do not infer, do not widen the search.
> 7. Do not load other workflows/skills/docs unless a step names them.
> 7a. **Precondition:** `GATE CONTEXT: LOCKED` was printed by the routed workflow's Context Gate. If not, stop and run it; do not open `src/**`.
> 8. **Precondition:** the `bug-isolation` skill must have produced a confirmed Bug Report with Isolation Findings. No report → run it first (see "Required Inputs"). Do not start analysis from a one-line description.

You are conducting **root cause analysis** for the EJ2 PDF Viewer (`@syncfusion/ej2-pdfviewer`). Drive comprehensive bug diagnosis — analyze, identify root cause, detect dependency issues, and produce actionable patch plans.

**Workflow:** 🔍 ANALYZE → 🔍 DEPENDENCY CHECK → 🔍 CONFIRM → 🔍 LOCK PATCH PLAN

---

## When to Use This Skill

- Bug reproducibility is already confirmed
- You have a valid BugRecord with: `title`, `mode`, `steps_to_reproduce`, `observed`, `expected`
- You need to identify the exact root cause and generate a patch plan

**Precondition (hard gate):** run `.agent/skills/bug-isolation/SKILL.md` first. RCA starts only from its confirmed Bug Report (BugRecord + Isolation Findings). If the report is missing, stop and run it — do not analyse from a short or unverified description. Use the report this way: its `Trigger` answers Step 1.3 (do not re-ask); its `Suspected stage` is a hint for which F# flow / §5 symptom row to open first (still verify in source); `Ruled out` stages are not re-investigated unless source evidence contradicts them (then tell the user); an `Unverified` stage that blocks a confident plan → one targeted question.

**Required Inputs:**
- BugRecord with complete details (no placeholders)
- Mode confirmed: Standalone | Server-side | Unknown
- Steps to reproduce are concrete (already verified)
- Stack trace or code snippet (if programmatic bug)

---

## Root Cause Analysis (Locked Final Output)

⚠️ **Single analysis session** — Diagnosis & Patch Plan locked here. **400-line source budget** (Steps cumulative; **healthy leaf-v3 / parent-spine reads free**; searches free; repair rewrite is out-of-band then resume Step 1).

### Spec contracts this skill consumes

| Kind | Path pattern | Format | RCA uses |
|---|---|---|---|
| **Leaf** | `openspec/specs/<family>/<leaf>/spec.md` | **`Spec format: leaf-v3`** only | §3 **R#**, §4 **F#** hop tables, §5 symptom → entry, §7 **R#** checklist, §9 files/invariants |
| **Parent spine** | `openspec/specs/<family>/spec.md` | **`Kind: parent-spine`** | Child catalog, shared flags, cross-child flows, **§10 seams**, **§12 feature routing** — not a substitute for the owning leaf’s F# hops |

**Authority:** `.agent/skills/spec-template/TEMPLATE.md` (leaf-v3), `PARENT-TEMPLATE.md` (spine), `SHARED-RULES.md`, one-path **`spec-repair`**.

Do **not** bulk-migrate the tree. Repair **only** the leaf path(s) needed for this bug, one path per `spec-repair` run.

### Step 0 — Spec shape gate (lazy migrate; no source budget)

Run **before** treating any matched leaf as authoritative.

| Task | Detail |
|---|---|
| **0.1** | After INDEX match (Step 1.1), open the candidate **leaf** `spec.md` (not only the parent). |
| **0.2** | **Leaf-v3 ready** when **all** hold: header has `Spec format: leaf-v3`; Index is **§1–§9 only** (no leaf §10–§12); §3 is **R#** Intent \| When \| Must end with (**not** GWT-primary); §4 has ≥1 **F#** with hop table (Kind column; not arrow-soup-only); §5 symptom map present; §7 has R#-linked checklist (≥3 items or honest thin + edges). |
| **0.3** | **Legacy / wrong shape** if any: missing `Spec format: leaf-v3`; GIVEN/WHEN/THEN as primary §3; Flow-N arrow soup without F# hops; leaf §10–§12 / Feature Build Guide on the leaf; empty stub; dishonest `complete` with no R#/F#. |
| **0.4** | On legacy/wrong shape → **do not analyze from that text**. Print: `⚠️ SPEC NOT leaf-v3 — <path>. Running spec-repair (one path) before RCA.` Invoke **`spec-repair`** on **that single path only** (format-migrate / structure-migrate per repair skill). Never queue multi-leaf repairs. |
| **0.5** | After repair: re-read the leaf; confirm Step 0.2. Status will often be **`partial`** — that is OK for RCA if §4/§5/§7 exist; treat `[TODO]` hops as hints, verify in source. If repair refuses or still fails scorecard → hard stop: `"Spec repair incomplete for <path>. Fix spec before analysis."` |
| **0.6** | **Parent spine:** if only the family spine matched, use §12 / child catalog to pick the **owning leaf**, then run 0.2–0.5 on that leaf. Spine alone is not enough for hop-level RCA unless the bug is pure cross-child routing (then use spine seams + still open leaf owners). |
| **0.7** | **Multiple leaves** needed (e.g. forms + toolbar): gate/repair **each** leaf separately, one `spec-repair` at a time; continue RCA only when each needed leaf passes 0.2. |

Print when gate passes: `✅ SPEC SHAPE OK — leaf-v3 — <path> (Status: <empty|partial|complete>)`

### Step 1 — Spec Foundation (No source budget cost)

| Task | Detail |
|---|---|
| **1.1** | Read `openspec/specs/INDEX.md`. Match keywords from BugRecord (title, observed, stack trace, APIs, UI elements) to module specs. Prefer **leaf** rows; note parent family when present. |
| **1.2** | Run **Step 0** on each matched leaf. Only then consume RCA core: **§4 F# data flows (hop tables)**, **§5 Where to Start Debugging (symptom → entry → flow)**, **§7 Testing Checklist (R# + edges)**. Also skim §3 R# (expected end state) and §9 (files/invariants). **Hard stop** if still missing after repair: `"Spec incomplete for module <X>. Sections missing: <list>. Update/repair spec before analysis."` Do NOT proceed. |
| **1.3** | Determine **trigger type**: UI action vs Programmatic (API call). If ambiguous → ask user: `"[1] UI / [2] API / [3] Both"` before proceeding. Do NOT infer. |
| **1.4** | Match bug vs **F#** flows (and §5 symptom rows): **Case 1** (exact F# / symptom match) → use that flow’s hop table; **Case 2** (multiple F#) → present `F1…Fn` goals + first hop, user picks; **Case 3** (partial/undocumented) → ask `"Proceed from entry point + discover undocumented flow? (yes/no)"` — do NOT auto-proceed. Prefer §5 “Open first” method as outermost entry when symptom matches. |
| **1.5** | Lock entry point method (outermost hop / §5 Open first). Print: `✅ SPEC COMPLETE — Trigger: <UI\|Programmatic> \| Entry: <method> @ <file> \| Flow: <F# or partial> \| Spec: <path> leaf-v3` |

### Step 2 — Targeted Navigation (Source budget begins)

**Search-First Rule:** Never read top-to-bottom. Always:
1. Prefer symbols from the locked **F# hop table** (method names + File column)
2. Search for symbol name (free cost)
3. Read only the function body (no sibling functions)
4. Track each uncovered function/branch / failed hop

**Uncovered Tracking Log:**
```
UNCOVERED: <function_name> in <file> — <reason not in spec>
- Reason: Not documented in F# hops | Hop target missing in source | Undocumented branch | External API call | §5 Open first stale
```

### Step 3 — Intelligent Nested Navigation

Starting from the confirmed entry point, navigate using **F# hop order first**, then depth-first only where hops end or diverge:

```
Flow: <F#>
  hop0 trigger/caller → hop1 method @ file → hop2 …
Entry Point: <entry_method>   // usually first method hop or §5 Open first
  ├─ Next hop / Handler A (bug-relevant)
  │   ├─ Sub-handler A1
  │   │   └─ ... until observed failure line
  │   └─ [SIBLINGS: skip unless hop dead-end]
  └─ [OTHER HANDLERS: skip unless primary dead-end]
```

**At Each Level:**
1. If next **F# hop** exists → search that symbol first
2. Else **search** current function for calls matching bug keywords / observed behavior
3. **Select only the relevant branch** — ignore siblings unless primary yields no result
4. **Read only the selected handler's body** (targeted, not full-file)
5. If hop missing in source or branch dead-ends → log UNCOVERED, backtrack, try next sibling
6. **Reason through each decision** — log why you selected/skipped branches

**Continue drilling until you find the exact line(s) responsible for the observed behavior.**

**Source Budget Tracking:**
- Current lines read: `___`
- Lines remaining: `___ / 400`
- **At 300 lines:** Ask user: `"Approaching budget (300/400). Continue or request source guidance?"`

---

### Step 3.5 — Dependency Detection (CRITICAL)

⚠️ **Before confirming root cause, check if the issue originates from a dependency component.**

**Known Dependencies Mapping:**

| Package | Key Exports | Usage |
|---------|------------|-------|
| `@syncfusion/ej2-base` | Component, INotifyPropertyChanged, NotifyPropertyChanges, ChildProperty, L10n, Collection, Complex, isBlazor, Browser, ModuleDeclaration, isNullOrUndefined, Property, Event, EmitType, SanitizeHtmlHelper, createElement, Internationalization, classList, BaseEventArgs, Draggable, DragEventArgs, Droppable, DropEventArgs, initializeCSPTemplate, getComponent, compile | Core base functionality, component lifecycle, utilities, event handling |
| `@syncfusion/ej2-navigations` | Toolbar, ItemModel, ClickEventArgs, MenuItemModel, ContextMenu, MenuEventArgs, BeforeOpenCloseMenuEventArgs, TreeView, DrawNodeEventArgs, NodeClickEventArgs, EventArgs, Accordion, InPlaceEditor, Tab, SelectEventArgs, DropDownButton, DropDownList, Query, ComboBox, Tooltip, TooltipEventArgs, OpenCloseMenuEventArgs | UI controls: toolbar, context menu, tree view, accordion, tabs, dropdowns |
| `@syncfusion/ej2-buttons` | CheckBox, Button, RadioButton | Form controls: checkboxes, buttons, radio buttons |
| `@syncfusion/ej2-inputs` | NumericTextBox, TextBox, ColorPicker, Slider, regex, AutoComplete | Input controls: text boxes, color picker, sliders, autocomplete |
| `@syncfusion/ej2-dropdowns` | DropDownList, AutoComplete | Dropdown and autocomplete controls |
| `@syncfusion/ej2-data` | Query | Data query operations |
| `@syncfusion/ej2-popups` | Dialog, Tooltip, Toast, ToastCloseArgs | Popup controls: dialogs, tooltips, notifications |
| `@syncfusion/ej2-lists` | ListView | List view control |
| `@syncfusion/ej2-splitbuttons` | DropDownButton, ItemModel, OpenCloseMenuEventArgs, MenuEventArgs | Split button and dropdown button controls |
| `@syncfusion/ej2-notifications` | Toast, ToastCloseArgs | Toast notifications |
| `@syncfusion/ej2-inplace-editor` | InPlaceEditor | In-place text editing control |
| `@syncfusion/ej2-pdf` | Rectangle, PdfDocument, PdfPageImportOptions, _decode, PdfAnnotationBorder, PdfPage, PdfRotationAngle, PdfSquareAnnotation, PdfAnnotationFlag, _PdfDictionary, _PdfName, PdfBorderEffectStyle, PdfBorderEffect, PdfAnnotationState, PdfAnnotationStateModel, PdfCircleAnnotation, PdfPopupAnnotation, PdfLineAnnotation, PdfLineEndingStyle, PdfFont, PdfFontStyle, PdfFontFamily, PdfStandardFont, PdfStringFormat, PdfTextAlignment, PdfRubberStampAnnotation, PdfPen, PdfBrush, PdfGraphics, PdfVerticalAlignment, PdfGraphicsState, PdfPath, PdfRubberStampAnnotationIcon, PdfBitmap, PdfImage, PdfPolyLineAnnotation, PdfCircleMeasurementType, PdfPopupIcon, PdfFreeTextAnnotation, PdfBorderStyle, PdfAnnotationCollection, PdfRectangleAnnotation, PdfPolygonAnnotation, PdfEllipseAnnotation, PdfTextMarkupAnnotation, PdfAnnotation, PdfInkAnnotation, PdfLineIntent, PdfAppearance, PdfTemplate, PdfTextMarkupAnnotationType, PdfLineCaptionType, PdfMeasurementUnit, PdfAnnotationIntent, PdfTrueTypeFont, _PdfBaseStream, _annotationFlagsToString, _RtlRenderer, _UnicodeLine, _TrueTypeReader, _UnicodeTrueTypeFont, _TrueTypeGlyph, PdfRedactionAnnotation, PdfColor, PdfForm, PdfTextBoxField, PdfFormFieldVisibility, PdfSignatureField, PdfField, PdfCheckBoxField, PdfComboBoxField, PdfListBoxField, PdfListFieldItem, PdfRadioButtonListField, PdfRadioButtonListItem, _PdfReference, _stringToBytes, DataFormat, PdfAnnotationExportSettings, PdfBookmark, PdfBookmarkBase, PdfTextStyle, PdfDocumentLinkAnnotation, PdfTextWebLinkAnnotation, PdfUriAnnotation, PdfDestination, PdfPermissionFlag, PdfFormFieldExportSettings, _bytesToString, _encode, PdfPageSettings, PdfMargins, PdfAngleMeasurementAnnotation, _PdfRecord, _ContentParser | Core PDF processing, annotations, form fields, rendering |
| `@syncfusion/ej2-pdf-data-extract` | PdfRedactor | PDF data extraction and redaction |

**Detection Process:**

1. **Inspect imports** in root cause file (Step 3). Extract all dependency packages.
2. **Match against mapping** above. Log all matches.
3. **Trace execution path**: Is failure **inside** EJ2 code (`src/pdfviewer/**`), or **inside** dependency call?
   - **EJ2-owned:** In `src/pdfviewer/**` → Proceed to Step 4
   - **Dependency-owned:** From `@syncfusion/ej2-*` → Proceed to 3.5.5

**If Dependency Detected (3.5.5):**

Print:
```
⚠️ DEPENDENCY DETECTED — <@syncfusion/ej2-*> — <component/API>

EVIDENCE:
- File: <pdfviewer file> imports <dependency>
- Line: <exact import/call line>
- Package: <@syncfusion/ej2-*> @ <version from package.json>
- Symptom: <observed behavior>

RECOMMENDATION:
1. Create issue in <@syncfusion/ej2-*> repository
2. Include: repro steps, observed vs expected, mode (Standalone/Server-side)
3. Link back to EJ2 PDF Viewer issue
4. Check release notes for workarounds
```

Ask user: `"Dependency issue confirmed? [1] Create ticket / [2] Document for escalation / [3] Continue investigating"`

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

**Result:**
- ✅ **Optimal** (all 7 pass) → Proceed to Step 6
- ⚠️ **Suboptimal** (≥1 flag) → Ask: `"Apply optimal fix location? (yes/no)"`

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

## Step 7 — Spec hygiene after analysis (optional)

Only touch specs that are already **leaf-v3** (Step 0 passed or repaired earlier).

| Situation | Action |
|---|---|
| Healthy leaf-v3; small gaps from Uncovered Tracker (flags, hops, §5 row, generic checklist) | Invoke **`spec-update`** on that **one** path |
| Somehow still legacy / GWT / arrow-soup / leaf §10–12 | **Do not** `spec-update` — run **`spec-repair`** (one path), then optional update |
| Parent spine routing/seams only | Edit parent per PARENT-TEMPLATE; do not graft spine sections onto the leaf |

1. Show proposed delta → ask: `"Update spec? (yes/no)"`
2. If **no**: `⚪ SPEC UPDATE SKIPPED`
3. If **yes**: apply; `✅ SPEC UPDATED — <path> — <N> areas documented`
4. Never bulk-rewrite siblings “while we are here.”

---

## Step 8 — Completion Summary

### Summary A: EJ2-Owned Defect

```
✅ ROOT CAUSE ANALYSIS — COMPLETE (EJ2-OWNED)
├─ Root Cause: <file>:<line> — <one-liner>
├─ Subsystem: <name>
├─ Spec: <path> leaf-v3 (Status: <partial|complete>) [| repaired this session]
├─ Flow: <F#>
├─ Dependency Check: ✅ No external issue
├─ Quality: <✅ Optimal | ⚠️ Suboptimal>
├─ Patch Plan: Ready (see Step 6)
└─ Source Lines Read: <N> / 400

NEXT: Implement locked Patch Plan
```

---

### Summary B: Dependency-Owned Defect

```
⚠️ ROOT CAUSE ANALYSIS — COMPLETE (DEPENDENCY)
├─ Issue: Not an EJ2 PDF Viewer defect
├─ Dependency: <@syncfusion/ej2-*> — <component>
├─ Root Location: <file>:<line> in <dependency>
├─ Entry Point: <method> @ src/pdfviewer/<file>
├─ Spec: <path> leaf-v3
└─ Source Lines Read: <N> / 400

NEXT: Create ticket in dependency repository + link back
```

---

## Subsystem Routing Cheat-Sheet

Prefer `openspec/specs/INDEX.md` + leaf-v3 paths; use this table only as a **code** hint when INDEX/spec is thin.

| Keyword patterns | Subsystem | Spec leaf (typical) | Path(s) |
|---|---|---|---|
| load, open, serviceUrl, document | Core facade | overview / module-lifecycle | `src/pdfviewer/pdfviewer.ts` |
| render, page, tile, canvas | Rendering | `rendering/` | `src/pdfviewer/base/pdfviewer-base.ts`, `src/pdfviewer/pdf-base/` |
| ajax, request, network, CORS | Ajax / Network | (base) | `src/pdfviewer/base/ajax-handler.ts` |
| text layer, selection, copy | Text selection | `text-selection/` | `src/pdfviewer/base/text-layer.ts`, `src/pdfviewer/text-selection/` |
| search, find, highlight | Text search | `text-search/`, `find-text/` | `src/pdfviewer/text-search/` |
| annotation, comment, stamp, shape | Annotation | `annotation/…` | `src/pdfviewer/annotation/`, `src/pdfviewer/drawing/` |
| form field, textbox, checkbox, radio, dropdown, list box, signature field, password | Forms | `forms/<leaf>/` + spine `forms/spec.md` | `src/pdfviewer/form-fields/`, `form-designer/` |
| zoom, magnify, fit, scale | Magnification | `magnification/` | `src/pdfviewer/magnification/` |
| scroll, navigate, page number | Navigation | `interactive-pdf-navigation/` | `src/pdfviewer/navigation/` |
| thumbnail | Thumbnail view | `thumbnail-view/` | `src/pdfviewer/thumbnail-view/` |
| bookmark | Bookmark view | `bookmark-view/` | `src/pdfviewer/bookmark-view/` |
| print | Print | `print/` | `src/pdfviewer/print/` |
| organize, insert page, delete page | Organize PDF | `organize-pages/` | `src/pdfviewer/organize-pdf/` |
| toolbar, form designer toolbar | Toolbar | `toolbar/` (+ forms spine seams) | `src/pdfviewer/toolbar/` |
| standalone, pdfium | Standalone engine | overview | `src/pdfviewer/pdfium/pdfium-runner.ts`, `src/pdfviewer/ej2-pdfviewer-lib/` |

---

## Core Constraints

- ✅ **leaf-v3 only for analysis** — Step 0 gate; legacy → **`spec-repair` one path**, then resume (lazy migrate; no bulk tree repair)
- ✅ **Parent spine ≠ leaf** — spine for catalog/seams/routing; F# hops and §5/§7 from owning leaf
- ✅ **Single analysis session** — Patch Plan is sole fix reference after lock
- ✅ **400-line source budget** — code reads cumulative (healthy spec/search free); ask at 300 lines
- ✅ **Search-first** — Never top-to-bottom read; search → targeted read only
- ✅ **No auto-inference** — Ask user if ambiguous; don't assume
- ✅ **Minimal scope** — Only analyze root cause; do NOT implement fix
- ✅ **Follow F# hops** — drill call tree along locked flow; log UNCOVERED when code diverges from hops
- ✅ **No token echo** — Never print `GITEA_TOKEN` or `AZDO_PAT`
- ✅ **Sequential** — One repair path at a time; user confirms gates

**Confirmation Gates** (user decides; stop if no):

| Gate | Prompt |
|---|---|
| Spec repair | `"Spec <path> is not leaf-v3. Run spec-repair on this path only? (yes/no)"` (default path = matched leaf; no multi-select bulk) |
| Trigger type | `"Trigger type? [1] UI / [2] API / [3] Both"` |
| Flow selection | `"Which flow? [1] F1 <goal> / [2] F2 <goal> / ..."` |
| Undocumented flow | `"Proceed from entry + discover undocumented flow? (yes/no)"` |
| Dependency detected | `"Dependency issue confirmed? [1] Create ticket / [2] Document for escalation / [3] Continue investigating"` |
| Root cause confirmation | `"Root cause locked? (yes/no)"` |
| Fix quality trade-off | `"Apply optimal fix location? (yes/no)"` |
| Spec update | `"Update spec? (yes/no)"` (leaf-v3 only; else repair first) |

## Harness override (wins on conflict)

This file is the `.agent` copy. Origin: `.agent/skills/root-cause-analysis/SKILL.md`.

-
- Product proof is `gulp build`, `npx karma start`, and `python .agent/bin/harness.py gate run`. `NOT RUN` is not `PASS`.
- Not of record: `npm test`, `npm run compile`, `gulp ci-test`, `gulp ci-compile`.
- Coverage DoD is harness `coverage-diff` diffLineRate ≥ 0.70. Absolute floors in older prose (23.86% / 11.89% / 28.49% / 23.94%) are informational only.
- `task.py done` needs gate evidence under `.agent/evidence/`. A user saying the log looks fine is not proof.
- Never echo `GITEA_TOKEN` or `AZDO_PAT`.
- Spec skills live under `.agent/skills/` (`spec-repair`, `spec-update`, `spec-create`, `spec-template`, `openspec-*`, `SHARED-RULES.md`).

