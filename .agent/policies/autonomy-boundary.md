---
id: autonomy-boundary
kind: policy
version: 1
appliesTo: [all]
severity: blocking
enforcedBy: [task.py done, DECISIONS-REQUIRED.md, escalation]
---

# Policy: Autonomy Boundary

Protects the product from invented decisions and protects momentum from unnecessary stops.
Every uncertainty goes into **exactly one** lane.

**Prime directive: never block the whole project on one open question.**

---

## 1. Three lanes

| Lane | Test | Cost if wrong |
|---|---|---|
| **DECIDE ALONE** | Internal, invisible to consumers | Local refactor |
| **ASSUME-PIN-RECORD** | Spec/requirement silent **and** reversal is one local change | One local change |
| **PARK FOR A HUMAN** | Scope, irreversible public API, legal/licensing, security, budget regression | Expensive or not ours |

If unsure, take the more conservative lane.

---

## 2. DECIDE ALONE

- Internal structure, private helpers, control flow inside the task’s files.
- Test layout within [`test-first.md`](test-first.md).
- Which existing Viewer module seam to use (`.agent/docs/ARCHITECTURE.md`).
- Still bound by gate-integrity, change-scope, public-api-stability.

---

## 3. ASSUME-PIN-RECORD

Both must hold: (1) ranks 1–2 (requirement + openspec) are silent or multi-reading, (2) reverse is one local change.

1. Choose the option best aligned with product docs + existing module behaviour **without** inventing public API.
2. Write the assumption under *Open questions* in the domain openspec (or task notes if spec file must not expand yet).
3. Pin with a test named with the task id.
4. Log a one-line assumption in [`PROJECT-STATE.md`](../PROJECT-STATE.md).

Do **not** use this lane to invent convenience public surface ([`requirement-fidelity.md`](requirement-fidelity.md)).

---

## 4. PARK FOR A HUMAN

Park (do not silently decide):

- New or breaking public exports / signature changes without an `api-change` task and approval path.
- Anything that weakens licensing, security, or banner rules.
- Requirement scope the user did not state (“also add X”).
- Lowering harness thresholds or dropping gates.
- Server URL / WASM hosting / customer environment credentials.

Record recommendation + `blocked_by` on the task; continue unrelated ready work.

---

## 5. Factory agents

Agents may run multi-phase loops unattended for routine bugfix/feature **inside** these lanes.
They must not present gate failure as success or skip `task.py` evidence rules.
