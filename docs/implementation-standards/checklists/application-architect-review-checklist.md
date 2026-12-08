---
title: Application Architect Review Checklist
address: checklist/application-architect/implementation-review
type: implementation-standard
owner: agent/sa
status: active
tags: [application-architect-review-checklist, implementation, standards]
aliases: [application-architect-review-checklist]
version: 1.6.1
last_updated: 2026-12-07
---

# Application Architect Review Checklist

## Plan review

- [ ] Check the [five plan answers](../../software-delivery-governance/workflows/implementation.md#plan-evidence) against source revisions and existing framework APIs. Reject avoidable code, missing justification and scope expansion before implementation.

## Design compliance

- [ ] Record the applicable [component handler checks](../../software-delivery-governance/work/agent-work-procedure.md#review-and-close) against the reviewed revision and changed code.

- [ ] The implementation satisfies the assigned requirement.
- [ ] The component Detailed Design is respected. For handlers, compare each supported operation and type with its interface, dispatch and DI registration. Check independent evidence for missing registrations and unsupported types.
- [ ] The design follows applicable EA technology guidance and major-version constraints.
- [ ] Verify [contract ownership and public surface](../architecture/contracts-and-public-surface.md#rules) against approved design and the exact candidate. Inspect published types and project references for global business contracts, combined component responsibilities and business artifacts in IFX or Util.
- [ ] No unauthorized dependency or unapproved technology was introduced.
- [ ] Each extraction has approval and satisfies [IFX scope](../architecture/architecture-and-vbd-boundaries.md#ifx-scope) when it targets shared infrastructure.

## Quality

- [ ] Code is clear, focused, and correctly named. Check the independent scan and disposition of each reuse finding against the exact candidate.
- [ ] Error, cancellation, nullability, and compatibility behavior are explicit.
- [ ] Test Developer evidence covers changed behavior.
- [ ] TA acceptance of coverage is recorded.
- [ ] Operational diagnostics are adequate.
- [ ] Security and data handling conform to standards.

## Governance

- [ ] Changed artifacts have the correct owner.
- [ ] Required Change Set and decision records exist.
- [ ] Surface Area and documentation are updated.
- [ ] The SA approved Detailed Design conformance. Any revised System Design has separate independent approval.
