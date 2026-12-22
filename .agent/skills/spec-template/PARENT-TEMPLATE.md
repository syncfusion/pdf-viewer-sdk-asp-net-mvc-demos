# <Module Family Name> — Module Spine

> **Status:** `empty` | `partial` | `complete`
> **Last updated:** YYYY-MM-DD
> **Kind:** `parent-spine`
> **Analyzed files:** (optional — parent spines cite children more than deep file lists)
> **Children root:** `openspec/specs/<module>/`

<!--
Parent specs are NOT mini debugging encyclopedias.
They orient agents: ownership, child index, cross-cutting seams, and where NOT to edit.
Leaf behavior lives in child Spec & Debugging Maps (TEMPLATE.md).
-->

---

## 1. Purpose & Ownership

<!--
What this family owns end-to-end, and what it deliberately does not own.
-->

- **Owns:** …
- **Does not own:** …
- **Primary host touchpoints:** `PdfViewer` properties/events/modules (names from source only)

---

## 2. Child Catalog

<!--
One row per child spec on disk. Keep links relative.
Status should match the child’s header when known; otherwise `unknown`.
-->

| Child | Spec | Responsibility (one line) | Status |
|---|---|---|---|
| Text box | [spec.md](./text-box/spec.md) | Single/multi-line text fields | `complete` |

---

## 3. Shared Flags & Cross-Cutting State

<!--
State that multiple children read/write. Do not duplicate every leaf flag.
-->

| Flag / State | Owner file | Consumers (children) | What it means |
|---|---|---|---|
| `name` | `src/...` | text-box, … | … |

`N/A` if children do not share runtime state.

---

## 4. Cross-Child Flows

<!--
Only flows that hop across children or exit the family.
For single-child behavior, link to the child §4 instead of copying.
-->

### Flow: <cross-cutting user goal>

```
[trigger] → … → [child A] → … → [child B or host] → [result]
```

- **Child details:** see `<child>/spec.md` §4 / §5
- **Notes:** …

---

## 5. Family Entry Points

<!--
Where agents should start when the bug/feature is ambiguous across children.
-->

| Symptom / ask | Start in child | Entry method | File |
|---|---|---|---|
| … | text-box | `method()` | `src/...` |

---

## 6. Shared Public API

<!--
Family-level settings/events on PdfViewer (or shared manager), not every leaf property.
-->

| API | Type | Default | Notes |
|---|---|---|---|
| `…` | `…` | `…` | … |

---

## 7. Family Testing Checklist

- [ ] Child catalog links resolve
- [ ] One smoke path per major child (or link to child §7)
- [ ] Cross-child / mode matrix (Standalone vs Server) if relevant

---

## 8. Change History

| Date | Type | Sections Updated | What changed |
|---|---|---|---|
| YYYY-MM-DD | structure-migrate | §1–§12 | Converted stub to parent spine |

---

## 9. Technical Map

### Main shared files
- `src/...` — role

### Depends on (other families)
- …

### Environment notes
- Standalone vs Server-side differences for this family

---

## 10. Family Seams (Where Features Plug In)

<!--
The spine’s most important feature section: stable extension surfaces for the family.
-->

| Seam | Kind | Location | Typical feature use | Guardrail |
|---|---|---|---|---|
| … | `ui-command` / `pipeline` / … | `src/...` | … | … |

---

## 11. Family Invariants

- **Invariant:** …
  - **Broken symptom:** …

---

## 12. Feature Routing Guide

<!--
Help agents pick the correct child and seam before coding.
-->

| Feature ask | Route to | Seam / API | Do not |
|---|---|---|---|
| Add new field type UX | `<child>` | §10 of child + family toolbar seam | Edit unrelated annotation leaf |
| Cross-field validation | parent shared manager | §10 family seam | Copy-paste per child |

### Default touch order
1. Identify child via §2 catalog  
2. Read child §1 / §10 / §12  
3. If missing child coverage → `spec-repair` that **one** child leaf  
4. Implement with minimal diff; update child spec via `spec-update`
