---
name: spec-repair
description: Diagnose and repair ONE existing Spec & Debugging Map at a time for dual bug+feature use. Use when a single module spec is stub/partial/legacy/dishonest-complete, needs structural migration to leaf-v3, or the user asks to repair/audit/upgrade a specific spec path. Never bulk-repair the tree.
---



# Spec Repair — one path → leaf-v3

Repair **exactly one** Spec & Debugging Map into **leaf-v3** dual-use form.

**Always load:** `.agent/skills/SHARED-RULES.md`  
**Body structure:** `.agent/skills/spec-template/TEMPLATE.md` (authoritative section order, tables, and hop format)

Do **not** require reading another leaf as a gold twin. Optional: skim a healthy leaf-v3 only if TEMPLATE is unclear — never hard-code a pilot path into this skill.

## Hard limits

- **One path per run.** Never bulk-repair `openspec/specs/**`.
- INDEX: at most **one** missing link for this target.
- Prefer **full-file rewrite** on `format-migrate` / structure-migrate (not heading renames alone).
- Do **not** edit RCA agents, AutoBugFix, or root-cause-analysis skills unless user explicitly unfreezes that stack.
- No-Prediction for **new** symbols; old leaf product facts may be compressed when they already name real APIs — mark hops `[TODO]` if not re-verified this session.
- 2000-line read budget; ask to continue if exceeded.
- After migrate: default **Status `partial`** until method hops re-verified.

## When to repair (vs create/update)

| Signal | Repair? |
|---|---|
| Missing / wrong `Spec format` | Yes — format-migrate |
| GWT-primary §3 | Yes |
| Arrow-soup §4 without F# hop tables | Yes |
| Leaf §10–§12 present | Yes — drop; parent owns seams/routing |
| Dishonest `complete` with weak RCA core | Yes |
| Healthy leaf-v3 small code delta | **No** → `spec-update` |
| Empty new module | **No** → `spec-create` |

## Phases

### Phase 0 — Lock target
- Single path from user (e.g. `openspec/specs/forms/<leaf>/spec.md`).
- Refuse multi-path lists.

### Phase 1 — Diagnose (read target leaf + TEMPLATE)
Classify issues against TEMPLATE / SHARED-RULES scorecard:
- structure (missing §§, wrong index)
- format (not leaf-v3, GWT, arrow soup, leaf §10–12)
- honesty (`complete` without gates)
- content gaps (thin flows, bad paths)
- symbol risk (names never seen in repo)

Record: keep facts / drop process prose / must-reverify hops.

### Phase 2 — Scorecard (minimum bar)

| Gate | Pass when |
|---|---|
| Header | Status, date, analyzed files, **`Spec format: leaf-v3`**, feature routing |
| Index | §1–§9 only |
| §3 | ≥1 **R#** Intent \| When \| Must end with (**GWT not required**) |
| §4 | ≥1 **F#** hop table; Kind column; ≥2 hops after trigger |
| §5 | ≥1 Symptom \| Open first \| File \| Flow \| One-line \| Skip unless |
| §6 | Host API table or honest N/A |
| §7 | ≥3 items; R# Verify \| Flow \| Entry (+ Edges) |
| §9 | Main files + Depends + **Invariants** |
| Forbidden cleared | No leaf §10–12; no GWT-primary; no arrow-soup-primary |
| Honesty | `complete` only if zero TODO and hops verified; else `partial` |

### Phase 3 — Choose strategy

| Strategy | When |
|---|---|
| **format-migrate (full rewrite)** | Legacy GWT + arrow soup / leaf-v2 / missing format |
| structure-migrate | Right ideas, wrong headings/order |
| completion-enrichment | leaf-v3 shape ok but thin/TODOs |
| honesty-pass | Shape ok; status/gates wrong only |

### Phase 4 — Rewrite (format-migrate playbook)

Mirror **TEMPLATE** section order and tables:

1. **Header + Index** leaf-v3 (`Spec format: leaf-v3`; feature routing → parent spine if known).
2. **§1 Purpose** — one product noun; does-not-own; collaborators.
3. **§2 Flags** — internal only + DOM anchors (compress old flag table; drop public props → §6).
4. **§3 R#** — compress each old Requirement/GWT cluster into one Intent/When/Must-end-with row (R1…Rn).
5. **§4 F#** — one flow per old Flow/cluster:
   - Goal / Start / End / Flags
   - Hops: `caller`/`trigger` → `method`… → `result`
   - Preserve real symbol names already cited in the old leaf.
   - Split designer vs viewer vs save when paths diverge.
6. **§5** — convert old entry-point table to symptom rows; map Flow column to F#.
7. **§6** — thin host API (drop internal-only rows into §2/§4).
8. **§7** — R# Verify/Flow/Entry from old checklist themes; Edges for mode/readonly/zoom/I/O.
9. **§8** — keep prior history; add `format-migrate` / `spec-repair` row.
10. **§9** — Main files, Depends, Used by, **Invariants**, Known issues, Env (fold old Technical Details).

**Drop:** GWT blocks, arrow-soup as primary, leaf seams/build guides, process coaching, leaf-specific pilot notes.

**Status:** `partial` after format-migrate unless every method hop search-verified this session.

### Phase 5 — Optional enrich-from-code
- Only if budget remains and user wants stronger hops.
- Search critical symbols; fix hop File paths.
- Still one file.

### Phase 6 — Report
- Path, strategy, scorecard pass/fail, status, R#/F# counts, what was dropped, remaining TODOs.
- Note: RCA stack untouched unless user unfroze it.

## Compression heuristics (any legacy leaf)

| Old shape | New leaf-v3 |
|---|---|
| GWT / Requirement essays | Dense **R#** Intent \| When \| Must end with |
| Flow N arrow soup | **F#** Goal/Start/End/Flags + hop table |
| Method entry encyclopedia | **§5** Symptom \| Open first \| File \| Flow \| One-line \| Skip unless |
| Public props mixed into flags | **§2** internal; **§6** host |
| Technical Details / leaf §10–12 | **§9** invariants + files; drop process §§ |
| Dishonest `complete` | **`partial`** + §8 format-migrate |

Preserve product facts already named in the old leaf (real APIs, DOM types, session keys, dual save paths). Do not invent new symbols.

## Refusal cases

- Multiple paths / "repair all forms/*"
- Requests to modify RCA/AutoBugFix unless user explicitly unfreezes
- Using repair to invent APIs not in old leaf or source
