---
title: Definition of Done
address: standard/implementation/definition-of-done
type: implementation-standard
owner: agent/sa
status: active
tags: [definition-of-done, implementation, standards]
aliases: [definition-of-done]
version: 1.3.0
last_updated: 2026-12-29
---

# Definition of Done

Apply these checks to the assigned deliverable. For a [contract-only package](../architecture/contracts-and-public-surface.md#contract-publication-before-service-implementation), verify independent build and consumption. Record publication separately and leave service and integration obligations open.

- [ ] The assigned requirement is correctly implemented.
- [ ] The approved Detailed Design and contracts are respected.
- [ ] No unauthorized artifact was modified.
- [ ] Independent Test Developers verified coverage and created or updated any missing tests under the TA-approved plan.
- [ ] All affected unit tests pass.
- [ ] TA-defined coverage requirements are met.
- [ ] For managed source changes, [prevention evidence](../../software-delivery-governance/workflows/clone-detection.md#mandatory-prevention) covers the actual writes, current index and integration candidate. No unresolved duplicate has entered the change.
- [ ] Build, analyzer, and formatting checks pass. Independent duplicate analysis covers the frozen implementation. Link findings and dispositions.
- [ ] Security and compatibility impacts were addressed.
- [ ] Surface Area and implementation documentation were updated.
- [ ] Required decision records exist.
- [ ] The work item identifies the changed artifact revisions.
- [ ] No unresolved blocking message remains.

## Increment completion

- [ ] The Governance Auditor has checked the [increment closure evidence](../../software-delivery-governance/workflows/clone-detection.md#increment-closure). No applicable hold remains.
