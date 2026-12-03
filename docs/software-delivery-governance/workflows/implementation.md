---
title: Implementation
address: governance/workflows/implementation
type: governance
owner: agent/ceo
status: active
aliases: [implementation]
tags: [governance, implementation]
version: 1.7.0
last_updated: 2026-12-03
---

# Implementation

## Before each development increment

Confirm suite readiness and the [planned delivery check](project-delivery.md#review-requirements-before-committing-work) for the affected scope. The PM schedules the first complete business use case and records real integration dependencies alongside contract and service assignments.

The affected AAs compare proposed requirements and designs with the current [Surface Area](../artifacts/surface-area.md) and actual implementations. Check planned and in-progress capabilities for overlapping work. Record the reviewed revisions, reuse opportunities, gaps and dependencies. For a new suite, record the empty baseline and available framework capabilities. The PM verifies coverage and sequences eligible work. The harness blocks increment start without this review. Revisit affected decisions when inputs change.

## Minimum implementation

Apply these steps in order to production, test, infrastructure and generated code, including corrections. The same scope and ownership constraints apply to generators and subagents.

1. **Reuse** suitable capabilities. Inspect the owning component, suite Surface Area, suite-local IFX and the adopted read-only `vc.Ifx` API before planning. Check existing fixtures, tooling or templates for the assigned discipline.
2. **Extend** an existing capability only within its responsibility, approved contract and change authority.
3. **Consolidate** confirmed duplication through the [reuse workflow](ifx-reuse-escalation.md). Preserve independent business rules that happen to look alike.
4. **Simplify** or remove unnecessary code within the assignment. Report unrelated cleanup separately.
5. **Create** only the missing behavior required by an approved requirement.

Exclude speculative features, unused extension points, unsupported abstractions, redundant wrappers and copies of existing framework behavior. Explain any necessary adapter or abstraction. Never trade readability, diagnostics, independent tests or VBD boundaries for fewer lines.

## Plan evidence

In the existing implementation plan, link each requirement to the proposed artifacts and record five answers.

- What code, Surface Area entries and versions were inspected, including searches without a match?
- Which capabilities will be reused or extended?
- Which needs remain unmet and why are the alternatives unsuitable?
- What new code is necessary for each remaining need?
- What can be removed, simplified or consolidated within scope?

The AA, TA or DevOps Architect checks the answers for their discipline against the actual sources. Reject missing evidence, unnecessary scope and a larger solution when a simpler correct alternative exists. The [agent work procedure](../work/agent-work-procedure.md#authorize-implementation) requires approval of the exact plan before writes. Repeat the search on resumption and reapprove affected plans when inputs change.

## Delivery

For components follow [contract-first sequencing](../../implementation-standards/architecture/contracts-and-public-surface.md#contract-publication-before-service-implementation). Publish the independently verified contract before service implementation. Start consumers against their approved published dependencies without waiting for the provider service.

The PM binds the approved LSI manifest and input revisions to the Change Set. Apply the [mandatory LSI gates](../validation/logical-software-integrity.md#mandatory-development-gates) throughout. Independent Test Developers implement TA-defined tests and the TA accepts verification evidence. Run [duplicate analysis and debt review](clone-detection.md) on the completed candidate. Invalidate dependent checkpoints on changed inputs and require reassignment before resumption.
