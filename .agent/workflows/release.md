---
id: release
kind: workflow
version: 1
invokes: [docs-writer]
binding: [autonomy-boundary, gate-failure-ask-user]
requires: [definition-of-done]
---

# release

Out of scope for the sample browser harness. Say so and ask the user. Do not ship a release.
