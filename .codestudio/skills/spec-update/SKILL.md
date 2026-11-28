---
name: spec-update
description: Update an existing Spec & Debugging Map after code changes. Use when a spec already exists with status `partial` or `complete` and you've made a bug fix, enhancement, feature, refactor, API change, test addition, or dependency change.
---

# How to Update an Existing Spec

## When to Use This

- A spec file exists for this module and has status `partial` or `complete`
- You just fixed a bug, added a feature, changed an API, refactored code, added a test, or changed dependencies
- You need to update the spec to reflect these changes

(Use `spec-create` instead if creating a spec from scratch.)

---

## Types of Changes

When you report what changed, use one of these:

| Change Type | What it means |
|---|---|
| `bug-fix` | You found and fixed a defect |
| `enhancement` | You improved or extended existing behavior |
| `new-feature` | You added a completely new capability |
| `refactor` | You reorganized code but kept behavior the same |
| `api-change` | You added/removed/renamed a public property or method |
| `test-added` | You added a test that clarifies behavior |
| `import-change` | You changed module dependencies |

---

## What You'll Need

1. **Path to spec file** — e.g., `openspec/specs/text-search/spec.md`
2. **Change type** — From the table above
3. **Changed source files** — List of `.ts` files you modified
4. **Summary of change** — One sentence description (e.g., "Added caching to improve search performance")

---

## Step-by-Step Process

### 1. Read the Current Spec
Read the existing spec file completely. Note any `[TODO]` markers—these might be resolved by your changes or any gaps are not covered by you.

### 2. Identify Which Sections Will Change

Different change types affect different sections:

| Section | Affected when… |
|---|---|
| Sec.1 Purpose | feature added or responsibility boundary changed |
| Sec.2 Flags | bug fixed, refactored, feature added, or API changed |
| Sec.3 Requirements | behavior improved/changed, feature added, test added |
| Sec.4 Flows | bug fixed, enhanced, feature added, or refactored |
| Sec.5 Entry Points | refactored, feature added, or API changed |
| Sec.6 Settings | API changed, feature added, or behavior enhanced |
| Sec.7 Checklist | anything that changes Sec.3 |
| Sec.8 Change Log | **always updated for every change** |
| Sec.9 Technical Notes | dependencies changed, refactored, or feature added |

### 3. Read Only Changed Code

Use the Search-First approach from SHARED-RULES.md:
- Find and read only the methods you added or modified
- Don't re-read methods you didn't change
- For each changed method, extract: flags set/cleared, methods called, inputs, outputs, any `// TODO` comments

### 4. Update Each Affected Section

**Sec.1 (Purpose)**
Only rewrite if what the module does fundamentally changed. Otherwise leave it alone.

**Sec.2 (Flags)**
Add new flags you found. Update existing ones if they changed. Remove only if deleted. Use exact names from code or mark `[TODO]` if unclear.

**Sec.3 (Requirements)**
Add new Requirement blocks for new features. Fix requirements that were wrong and mark with `<!-- CORRECTED date -->`. Add scenarios from new tests.

**Sec.4 (Flows)**
Add new flows for new features. Update existing flows only if the path changed. If you see `[TODO: continues in file.ts]` and you analyzed that file, replace it with the real flow.

**Sec.5 (Entry Points)**
Add new methods for new features. Update descriptions if they became clearer. Delete only if removed from code.

**Sec.6 (Settings)**
Add/update/delete only what actually changed in the code.

**Sec.7 (Checklist)**
Add test items for new requirements. Update verification steps if behavior changed.

**Sec.8 (Change Log)**
Always add a new row at the top (most recent first):
```
| Today's date | change-type | Sec.2, Sec.4 | file.ts | One-line summary | - |
```

**Sec.9 (Technical Notes)**
Append newly analyzed files to the list. Update dependencies. Add any new `// TODO` comments you found.

### 5. Handle [TODO] Markers

For each `[TODO]` in the spec:
- If you just analyzed that file → replace the `[TODO]` with the real information
- If you didn't analyze that file → leave it alone
- Never delete a `[TODO]` without replacing it with real content

### 6. Update the Header

- Change `Last updated:` to today's date
- Add any new files to the `Analyzed files:` list
- Set `Status:` to `complete` if zero `[TODO]` remain; `partial` otherwise
- Never downgrade to `empty`

### 7. Write the Changes

Use `replace_string_in_file` for each section you changed. Don't rewrite the whole file.

### 8. Update INDEX.md

**If only a new file is generated**, add the **Spec File** entry with the corresponding module name to INDEX.md.

---

## Key Rules

- **Keep diffs small** — only change what actually changed
- **No rewriting unchanged sections** — don't reorganize or reformat
- **Never remove documented behavior** unless you confirmed it was deleted
- **If unsure whether something changed** → leave it alone
- **Always update Change Log** — every change gets a row

---

## What to Report When Done

1. List which sections were updated
2. List which `[TODO]` items were resolved
3. List any new `[TODO]` items added
4. Current spec status (`partial` or `complete`)
5. Total lines of code read
6. Top 3 files to read next to resolve remaining `[TODO]` items