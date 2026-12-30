---
title: Work Acceptance
address: governance/work/work-acceptance
type: governance
owner: agent/ceo
status: active
aliases: [work-acceptance]
tags: [governance, work-acceptance]
version: 1.10.0
last_updated: 2026-12-29
---

# Work Acceptance

The executing agent reports readiness; the correct authority accepts the result; the PM closes the work. Dev work is complete when assigned requirements are correctly implemented, required unit tests exist, and all associated unit tests pass. Require [independent System Design approval](../../the-method/system-design/design-validation.md#completion) before the SA accepts AA Detailed Design conformance.

Accept a [contract-only work item](../../implementation-standards/architecture/contracts-and-public-surface.md#contract-publication-before-service-implementation) on its approved scope and independent contract evidence. Confirm publication before dependent work. A contract receipt does not close service, integration or product acceptance. Require the actual provider and consumer revisions for the integration decision.

## Instruction consistency

For every change to vc.Governance, vc.Agentic, vc.Ifx or vc.Lingua, require a successful **Instruction consistency** check for the exact candidate before acceptance, merge or publication. This includes code, configuration, generated files and documentation. Each repository maintains its own checks. The consuming suite cannot authorize changes to these repositories.

1. Compare the changed behavior with the owning rule and affected instructions, templates, skills and adapters. Record the reviewed paths or explain why the change has no instruction impact.
2. Correct conflicts at the owning source and update affected consumers. Add a regression check for a repeatable contradiction. For coordinated changes, verify dependencies against the adopted revisions and record the revisions tested.
3. The reviewer records the candidate commit and successful check link with the review decision. Missing, skipped, cancelled, failed or stale checks and unresolved semantic conflicts block acceptance. Recheck after any candidate change, including merge queue integration. A passing script cannot resolve an ownership dispute.

Use the stable job name `Instruction consistency` when configuring required GitHub status checks. Each repository's maintenance instructions specify its local command. A local run supports review and cannot replace the CI result.

## Code review and acceptance

- The PO validates that the reviewed implementation supports the approved use cases and feature requirements.
- The SA validates conformance with the approved System Design.
- The [specialist AA](../authority/ownership.md#specialist-assignments) reviews the applicable schema, environment or client implementation. Require independent migration reconciliation, observed environment conformance or journey evidence as applicable. The PO decides UAT for each required journey.
- The AA validates conformance with the approved Detailed Design.
- The EA validates that the implementation conforms to approved technology decisions and technology guidance. The EA does not make new component-level technology selections during code review; any gap or conflict follows the standard escalation path.
- The TA accepts test implementation, test harnesses, environment suitability, coverage and evidence against TA-owned test requirements and verification design. Product acceptance remains with the PO.
- The Security Architect records the impact disposition and reviews affected controls. The DevOps Architect accepts affected pipeline and operational work against the approved plan. Neither accepts their own implementation.
- A finding returns to the owner of the affected requirement or design for resolution. PM closes the work only after required review and verification decisions are recorded.

For protected implementation work, reject any change without the complete [prevention and write evidence](../workflows/clone-detection.md#mandatory-prevention). Verify that independent review covers the delivered bytes and the current integration baseline. A prior package decision does not authorize a changed result.

Verify [scan evidence and debt dispositions](../workflows/clone-detection.md) for the candidate. For an approved [IFX migration](../workflows/ifx-reuse-escalation.md), verify the actual caller uses the accepted shared code and the duplicate was removed. A dismissed match requires its rationale.

Require the [independent evidence](../validation/logical-software-integrity.md#independent-evidence) for the exact candidate. Reject a matching manifest with an unconfirmed run, identity or artifact. Record each decision against the final candidate and apply the [review and closure procedure](agent-work-procedure.md#review-and-close). For merged work, include the [post-merge branch cleanup outcome](../../implementation-standards/verification-and-delivery/build-and-continuous-integration.md#post-merge-branch-cleanup) in the closure record.
