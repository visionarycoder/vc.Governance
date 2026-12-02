---
title: Work Acceptance
address: governance/work/work-acceptance
type: governance
owner: agent/ceo
status: active
aliases: [work-acceptance]
tags: [governance, work-acceptance]
version: 1.2.0
last_updated: 2026-12-02
---

# Work Acceptance

The executing agent reports readiness; the correct authority accepts the result; the PM closes the work. Dev work is complete when assigned requirements are correctly implemented, required unit tests exist, and all associated unit tests pass. AA design work completes when the SA approves requested System Design/Detailed Design shape changes.

## Code review and acceptance

- The PO validates that the reviewed implementation supports the approved use cases and feature requirements.
- The SA and AA validate technical conformance with the approved System Design, Detailed Design, and EA technology guidance.
- The EA owns suite-level technology selections and requirements; the EA does not review individual component code.
- The TA retains verification-design and test-evidence acceptance authority. Product acceptance remains with the PO.
- A finding returns to the owner of the affected requirement or design for resolution. PM closes the work only after required review and verification decisions are recorded.

When work resumes after the [IFX reuse-escalation workflow](../workflows/ifx-reuse-escalation.md), acceptance verifies that the DA leveraged the IFX shared code instead of reimplementing it.
