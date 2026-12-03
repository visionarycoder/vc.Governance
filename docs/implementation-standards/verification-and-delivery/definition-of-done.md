---
title: Definition of Done
address: standard/implementation/definition-of-done
type: implementation-standard
owner: agent/sa
status: active
tags: [definition-of-done, implementation, standards]
aliases: [definition-of-done]
version: 1.2.0
last_updated: 2026-12-03
---

# Definition of Done

Developer implementation is ready for acceptance only when:

- [ ] The assigned requirement is correctly implemented.
- [ ] The approved Detailed Design and contracts are respected.
- [ ] No unauthorized artifact was modified.
- [ ] Relevant unit tests were created or updated.
- [ ] All affected unit tests pass.
- [ ] TA-defined coverage requirements are met.
- [ ] Build, analyzer, and formatting checks pass. Independent duplicate analysis covers the frozen implementation. Link findings and dispositions.
- [ ] Security and compatibility impacts were addressed.
- [ ] Surface Area and implementation documentation were updated.
- [ ] Required decision records exist.
- [ ] The work item identifies the changed artifact revisions.
- [ ] No unresolved blocking message remains.

## Increment completion

- [ ] The Governance Auditor has checked the [increment closure evidence](../../software-delivery-governance/workflows/clone-detection.md#increment-closure). No applicable hold remains.
