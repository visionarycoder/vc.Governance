---
title: Work Acceptance
address: governance/work/work-acceptance
type: governance
owner: agent/ceo
status: active
aliases: [work-acceptance]
tags: [governance, work-acceptance]
version: 1.8.1
last_updated: 2026-12-04
---

# Work Acceptance

The executing agent reports readiness; the correct authority accepts the result; the PM closes the work. Dev work is complete when assigned requirements are correctly implemented, required unit tests exist, and all associated unit tests pass. Require [independent System Design approval](../../the-method/system-design/design-validation.md#completion) before the SA accepts AA Detailed Design conformance.

Accept a [contract-only work item](../../implementation-standards/architecture/contracts-and-public-surface.md#contract-publication-before-service-implementation) on its approved scope and independent contract evidence. Confirm publication before dependent work. A contract receipt does not close service, integration or product acceptance. Require the actual provider and consumer revisions for the integration decision.

## Code review and acceptance

- The PO validates that the reviewed implementation supports the approved use cases and feature requirements.
- The SA validates conformance with the approved System Design.
- The [specialist AA](../authority/ownership.md#specialist-assignments) reviews the applicable schema, environment or client implementation. Require independent migration reconciliation, observed environment conformance or journey evidence as applicable. The PO decides UAT for each required journey.
- The AA validates conformance with the approved Detailed Design.
- The EA validates that the implementation conforms to approved technology decisions and technology guidance. The EA does not make new component-level technology selections during code review; any gap or conflict follows the standard escalation path.
- The TA accepts test implementation, test harnesses, environment suitability, coverage and evidence against TA-owned test requirements and verification design. Product acceptance remains with the PO.
- The Security Architect records the impact disposition and reviews affected controls. The DevOps Architect accepts affected pipeline and operational work against the approved plan. Neither accepts their own implementation.
- A finding returns to the owner of the affected requirement or design for resolution. PM closes the work only after required review and verification decisions are recorded.

Verify [scan evidence and debt dispositions](../workflows/clone-detection.md) for the candidate. For an approved [IFX migration](../workflows/ifx-reuse-escalation.md), verify the actual caller uses the accepted shared code and the duplicate was removed. A dismissed match requires its rationale.

Require the [independent evidence](../validation/logical-software-integrity.md#independent-evidence) for the exact candidate. Reject a matching manifest with an unconfirmed run, identity or artifact. Record each decision against the final candidate and apply the [review and closure procedure](agent-work-procedure.md#review-and-close).
