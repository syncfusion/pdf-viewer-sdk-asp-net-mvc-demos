---
id: _catalog
kind: skill-catalog
version: 1
---

# Installed Skills Catalog

`.agent/skills/` wins on conflict with `.codestudio/skills/`.

| Skill | Purpose |
|---|---|
| `SHARED-RULES.md` | Cross-cutting rules |
| `bug-isolation` | Confirmed bug report before RCA |
| `root-cause-analysis` | Patch plan for a sample defect. No production edit. |
| `spec-create` | New spec at `openspec/specs/` |
| `spec-repair` | Repair one spec leaf |
| `spec-update` | Update a spec after a change |
| `spec-template` | Spec templates |
| `openspec-explore` | Clarify before a change |
| `openspec-propose` | Proposal artifacts. Do not implement from this skill alone. |
| `openspec-apply-change` | Apply an approved change. Out of scope unless the user expands the task. |
| `openspec-archive-change` | Archive a completed change |
| `create-pr` | PR via built-in Gitea integration. No gitea-ops. |
| `azure-devops-ops` | Azure DevOps CRUD |

Not installed: gitea-ops, test-case-writer, test-case-validator. This repo has no test suite.
