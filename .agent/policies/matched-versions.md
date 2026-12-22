---
id: matched-versions
kind: policy
version: 1
appliesTo: [dependency-upgrade]
severity: blocking
enforcedBy: [workflows/dependency-upgrade.md]
---

# matched-versions

Syncfusion NuGet packages in `packages.config` stay on one version unless the user explicitly accepts skew. Do not commit `package-lock.json` (it is gitignored). Do not invent a second version pin in sample views.
