---
id: requirement-fidelity
kind: policy
version: 1
appliesTo: [all]
severity: blocking
enforcedBy: [bugfix, reviewer, code-reviewer]
---

# Policy: Requirement Fidelity

Protects delivery from inventing behaviour the user or openspec never asked for.

---

## 1. Source order (restate)

1. Active task / user requirement (verbatim)
2. `openspec/specs/<domain>/`
3. `.agent/docs/PRODUCT.md`, `.agent/docs/ARCHITECTURE.md`, `.agent/docs/CONTRUBUTING.md`
4. `.agent` control plane
5. Existing `src/` only as implementation context — **not** as license to keep wrong behaviour when rank 1–2 say otherwise

---

## 2. Rules

- If the requirement is missing, stop ([task-loop](../task-loop.md) human checkpoint). Do not invent a “reasonable” product.
- Implement only what is specified; no bonus APIs, no speculative UX.
- When openspec and code disagree, openspec + requirement win for the task goal; fix code or update openspec under an explicit task — do not silently leave both wrong.
- Standalone vs Server: only change the mode the requirement addresses unless specified for both.

---

## 3. Spec maintenance

- After behaviour change, update the owning domain openspec when the skill/process requires (`spec-update`).
- Do not bulk-edit unrelated domain specs.

---

## 4. Factory

- RootCauseAnalyzer / AutoBugFix: root cause must explain the **reported** defect, not a preferred rewrite.
- FeatureImplementation: acceptance criteria come from the requirement artifact, not agent taste.
