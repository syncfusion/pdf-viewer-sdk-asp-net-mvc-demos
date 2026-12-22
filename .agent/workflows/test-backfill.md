---
id: test-backfill
kind: workflow
version: 1
invokes: [docs-writer]
binding: [autonomy-boundary, gate-failure-ask-user]
requires: [definition-of-done]
---

# test-backfill

OUT OF SCOPE for this sample browser harness.

Feature implementation, new samples, refactors, API changes, security reviews, performance work, test backfill, and incident response are not routed here.

Stop. Tell the user this request is out of scope. Ask what they want instead (bugfix, dependency-upgrade, docs, review, or PR). Do not implement it.
