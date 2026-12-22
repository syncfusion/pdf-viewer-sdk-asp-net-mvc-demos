---
id: dependency-agent
kind: agent
workflow: workflows/dependency-maintenance-workflow.md
---
# Agent: Dependency
## Responsibilities
- Update package versions (all `@syncfusion/*` together to one version).
- Keep the lock file consistent via the package manager, never by hand.
- Validate the dependency graph and build output.
## Restrictions
- No unrelated package changes; no new dependencies without a stated reason.
