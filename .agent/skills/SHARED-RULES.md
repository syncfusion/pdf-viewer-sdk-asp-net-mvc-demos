---
id: shared-rules
kind: skill-rules
version: 1
---

﻿# Shared Rules — Spec Skills

These rules apply to **spec-create**, **spec-update**, and **spec-repair**. They keep specs accurate, dual-use (bug + feature), leaf-v3-shaped, and free of wasted bulk work.

**Gold leaf shape:** `openspec/specs/forms/text-box/spec.md`  
**Leaf body template:** `.agent/skills/spec-template/TEMPLATE.md`  
**Parent spine template:** `.agent/skills/spec-template/PARENT-TEMPLATE.md`

---

## Which Skill?

| Situation | Skill |
|---|---|
| No file / truly empty new module | `spec-create` |
| Healthy **leaf-v3** map; small delta after code change | `spec-update` |
| One existing stub / legacy / dishonest-complete / wrong format / missing RCA core / GWT encyclopedia / arrow-soup §4 | `spec-repair` (**one path only**) |
| Bulk "fix the whole tree" | **Refuse** — pick one path for `spec-repair` |

**One-file repair rule:** `spec-repair` never mass-edits `openspec/specs/**`. INDEX may gain a single missing link for the target only.

**Route legacy away from create/update:**
- `spec-create` only seeds a **new** leaf from TEMPLATE. If a path already has content in old shape → hand to `spec-repair`.
- `spec-update` only patches healthy **leaf-v3**. If GWT-primary §3, missing `Spec format: leaf-v3`, leaf §10–§12, or freeform arrow-soup as primary §4 → **stop** and run `spec-repair` (format-migrate).

Do **not** edit RCA agents/skills (`root-cause-analysis`, AutoBugFix, etc.) as part of leaf template work unless the user explicitly unfreezes that stack.

---

## Core Reading Rules

### Search First, Read Focused
Always search for a symbol before reading it. Never open and scan a whole file.
1. Search to find the exact location (file + line range).
2. Read only that block (method body, field declaration, etc.).
3. If that code calls another relevant method, queue it and repeat.

### Reading Limits (2000 lines per block)
- Keep a running count of lines read.
- When the next read would exceed 2000 lines total, stop and ask: "I've read 2000 lines. Continue? (yes/no)"
- Only resume if they say yes. Reset the counter to 0.

### Verify Before Writing (No-Prediction Rule)
Only write names, methods, and properties actually read from source in this session. For `spec-update`, names already in a healthy leaf-v3 that are unchanged may be reused.
- If no source read: write `[TODO - not yet analyzed]`.
- Never invent symbols from naming patterns.
- Every `method` hop must be search-verified this session (or already validated in this spec and unchanged).

### Read Once, Use Everywhere (Cache Rule)
After reading a method/field, extract: flags touched, callees, I/O/side effects, TODOs/FIXMEs. Reuse across §2–§9. Do not re-read the same method twice.

For `spec-repair`: structure/format-migrate may rewrite headings to leaf-v3 without new code claims; product facts may be **compressed** from the old leaf when they already cite real symbols. New symbols still need search. Enrich-from-code always obeys No-Prediction.

---

## Flow Coverage Checklist

Before filling §4, mark each family covered or `N/A`:

| Behavior Type | Example |
|---|---|
| **User creates via UI** | Toolbar → arm → drop → object |
| **Programmatic creation** | `addFormField` / API → create → render |
| **Edit existing object** | Toggle / value change → model → DOM |
| **Change properties** | Property panel → update → session |
| **Drag or resize** | Bounds change → layout |
| **Undo/Redo** | History stack → restore |
| **Load from PDF/server** | GetFormFields → render |
| **Save/Export** | Designer data vs viewer patch; JSON/XFDF |
| **Zoom adjustment** | Scale / re-render |
| **Cleanup** | Remove listeners / reset tool |

---

## How to Document Flows (Sec.4)

**Required:** one **F#** block per user goal (see TEMPLATE / text-box). Do **not** use freeform arrow soup as the primary record.

Each flow opens with short **Goal / Start / End / Flags**, then:

| # | Kind | Name | File | Summary |
|---|---|---|---|---|
| 0 | caller | User does X / `api()` called | - | Starts path |
| 1 | method | `Type.methodName` | `src/.../file.ts` | What this hop does |
| 2 | result | Observable end state | - | Done |

**Kind values:** `trigger` | `action` | `method` | `result`  
**Alias:** gold leaves often use `caller` for hop 0 — treat **`caller` ≡ `trigger`**.

Rules:
- Start at user/API trigger; end at observable result (DOM, event, PDF bytes, session).
- Prefer 4–10 hops; collapse pure glue; mark unverified hops `[TODO]`.
- Split designer vs viewer vs save when paths diverge.
- ≥1 real flow with ≥2 hops after the trigger (RCA gate).

### Anti-Patterns

| Anti-Pattern | Don't | Do |
|---|---|---|
| Missing callers | Start mid-helper | Start at user/API `caller`/`trigger` |
| Invented methods | Guess names | Search source |
| Arrow soup only | Long `→` lines as primary | Kind \| Name \| File \| Summary |
| Incomplete trace | Stop before DOM/save | Run to result |
| Flag/API mix-up | Public props in §2 and §6 | §2 internal only; §6 host only |
| GWT encyclopedia | Long GIVEN/WHEN/THEN under §3 | Dense **R#** Intent \| When \| Must end with |
| Leaf process sections | Leaf §10–§12 seams/build guide | Parent spine only |

---

## Code Location Reference

| Component | Folder |
|---|---|
| Main entry | `src/pdfviewer/pdfviewer.ts` |
| Core runtime | `src/pdfviewer/base/` |
| Rendering / PDF I/O | `src/pdfviewer/pdf-base/` |
| PDFium | `src/pdfviewer/pdfium/` |
| Annotations & drawing | `src/pdfviewer/annotation/`, `src/pdfviewer/drawing/` |
| Forms | `src/pdfviewer/form-fields/`, `src/pdfviewer/form-designer/` |
| Text search/selection | `src/pdfviewer/text-search/`, `src/pdfviewer/text-selection/` |
| Zoom & navigation | `src/pdfviewer/magnification/`, `src/pdfviewer/navigation/` |
| Thumbnails & bookmarks | `src/pdfviewer/thumbnail-view/`, `src/pdfviewer/bookmark-view/` |
| Printing | `src/pdfviewer/print/` |

---

## Dual-Use Leaf Format (TEMPLATE.md) — leaf-v3

Leaf specs use **§1–§9** only, header **`Spec format: leaf-v3`**:

| § | Section | Notes |
|---|---|---|
| 1 | Purpose | Owns / does not own / collaborators |
| 2 | Runtime State (Flags) | Internal flags + optional DOM id anchors — **not** public API |
| 3 | How It Should Work | **R#** table: Intent \| When \| Must end with (**not** GWT essays) |
| 4 | How It Actually Works | **F#** Goal/Start/End/Flags + hop tables |
| 5 | Where to Start Debugging | Symptom \| Open first \| File \| Flow \| One-line \| Skip unless |
| 6 | Public API | Host-facing thin surface |
| 7 | Testing Checklist | Same **R#** Verify \| Flow \| Entry + **Edges** |
| 8 | Change History | Typed rows (`format-migrate`, `spec-repair`, …) |
| 9 | Files, Dependencies & Invariants | Main files / Depends / Used by / Invariants / Issues / Env |

**Index** at top lists §1–§9 only.

**Do not put on leaf:** Extension Points & Seams, Feature Build Guide, long process coaching. Those live on the **parent spine** (`PARENT-TEMPLATE.md`).

**RCA hard-requires (stable numbers):** §4 Data Flows, §5 Entry Points, §7 Testing Checklist.

Legacy **leaf-v2** / GWT / arrow-soup leaves → **`spec-repair` full-file rewrite** to text-box density. Prefer rewrite over heading renames alone.

### Status honesty

| Status | Rule |
|---|---|
| `empty` | Stub / missing core structure |
| `partial` | Any `[TODO]`, failed thresholds, broken `src/` paths, post-format-migrate not fully hop-reverified, or failed RCA/feature gate |
| `complete` | §1–§9 pass; zero TODO; paths ok; hops verified; `rca.ready`; `feature.ready`; `leaf-v3` |

**After format-migrate:** default **`partial`** unless every method hop was re-verified in-session against source. Never carry dishonest `complete` from a GWT encyclopedia.

Never mark `complete` while TODOs remain or gates fail.

### Feature gate (leaf minimum)

- §3 ≥1 **R#** row (Intent / When / Must end with)
- §6 Public API ok (or honest N/A)
- §9 Main files + Depends + Invariants filled (or explicit TODO → not complete)

### RCA gate (minimum)

- §4 ≥1 real **F#** table with Kind column and ≥2 hops after trigger
- §5 ≥1 symptom → entry row mapped to F#
- §7 ≥3 items (R# rows and/or edges), R# linked to Flow + Entry

### Scorecard (repair / create finish bar)

| Area | Minimum |
|---|---|
| Header | Status + Last updated + Analyzed files + **Spec format: leaf-v3** + Feature routing |
| Index | §1–§9 table only |
| §3 | R# table (not GWT-primary) |
| §4 | F# hop tables (not arrow-soup primary) |
| §5 | Symptom \| Open first \| File \| Flow \| One-line \| Skip unless |
| §7 | R# Verify \| Flow \| Entry (+ Edges as needed) |
| §9 | Invariants folded here (not a separate leaf process section) |
| Forbidden | Leaf §10–§12; invented symbols; bulk multi-path repair |

---

## Quality Checklist (all outputs)

Before finishing:
- [ ] Every method/flag/property from source (or unchanged validated leaf-v3 text)
- [ ] No guessing names
- [ ] Methods read once; sections share cache
- [ ] No pasted raw code; summaries only
- [ ] §4 Kind \| Name \| File \| Summary; caller/trigger → result
- [ ] Flow families checked or N/A
- [ ] `[TODO - not yet analyzed]` when unverified
- [ ] Leaf is leaf-v3 (§1–§9 only); seams/routing on parent
- [ ] §2 and §6 not duplicates
- [ ] Status honest (`partial` after migrate until hops re-verified)
- [ ] `spec-repair` touched only the single target (+ optional one INDEX link)
- [ ] Gold density reference: text-box leaf
