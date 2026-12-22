---
id: spec-update
kind: skill
version: 1
---

# Spec Update — leaf-v3 deltas only

Apply **small, honest deltas** to a **healthy leaf-v3** Spec & Debugging Map after code changes.

**Always load:** `.agent/skills/SHARED-RULES.md`  
**Template reference:** `.agent/skills/spec-template/TEMPLATE.md`  
**Gold density:** `openspec/specs/forms/text-box/spec.md`

## When to use

| Case | Action |
|---|---|
| Spec is **leaf-v3**, Index §1–§9, R# + F# hop tables present | **Update** touched sections only |
| Missing `Spec format: leaf-v3` | **Stop** → `spec-repair` |
| §3 is GWT-primary / scenario encyclopedia | **Stop** → `spec-repair` |
| §4 is arrow-soup primary (no Kind\|Name\|File\|Summary F#) | **Stop** → `spec-repair` |
| Leaf still has §10–§12 process sections | **Stop** → `spec-repair` |
| Status `complete` but empty RCA core / dishonest | **Stop** → `spec-repair` |
| No file / empty stub | **Stop** → `spec-create` |
| Bulk tree update | **Refuse** — one path |

## Non-negotiables

- Delta only: do not reformat the whole file if shape is already leaf-v3.
- Preserve stable R#/F# IDs when behavior unchanged; add R#/F# for new behavior; never silently renumber without §8 note.
- No-Prediction + 2000-line budget.
- §2 internal vs §6 public still split.
- Do not add leaf §10–§12.
- Do not edit RCA agents/skills unless user unfreezes them.
- After fix/feature: update §4/§5/§7/§8 (and §2/§6/§9 if flags/API/files changed).

## Preflight (must pass before edit)

1. Open target `spec.md`.
2. Confirm header has `Spec format: leaf-v3`.
3. Confirm Index lists §1–§9 only (no leaf Feature Build / Seams).
4. Spot-check §3 is R# table; §4 is F# hop tables; §5 symptom table; §7 R# checklist.
5. If any preflight fails → print route to `spec-repair` and **exit without patching**.

## Workflow

### 1. Diff scope
- List code files/methods changed this task.
- Map each change to leaf sections (usually §4 flow hops, §5 symptoms, §7 proof, §2 flags, §6 API, §9 files).

### 2. Verify symbols
- Search changed methods; read focused bodies; cache.
- Reuse unchanged hop text from existing leaf-v3 without re-read when still accurate.

### 3. Patch
- Update only affected F# / R# / rows.
- Add Edges for new failure modes.
- §8 row: type `bug-fix` | `enhancement` | `new-feature` | `refactor` | `api-change` | `test-added` | `import-change` | etc.
- Adjust Status: clear TODOs only when verified; demote to `partial` if new TODOs or broken hops.

### 4. Finish
- Quality checklist (SHARED-RULES).
- Report: path, sections touched, R#/F# added/changed, status, follow-ups.

## Anti-patterns

- Using update to "migrate format" (that is repair).
- Rewriting whole §3 into GWT.
- Replacing hop tables with arrow soup.
- Marking `complete` while TODOs remain.
- Touching unrelated leaves or bulk INDEX rewrites.
