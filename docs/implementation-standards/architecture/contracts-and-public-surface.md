---
title: Contracts and Public Surface
address: standard/implementation/contracts
type: implementation-standard
owner: agent/sa
status: active
tags: [contracts-and-public-surface, implementation, standards]
aliases: [contracts-and-public-surface]
version: 1.2.0
last_updated: 2026-12-03
---

# Contracts and Public Surface

## Rules

- The owning Application Architect controls each component contract.
- Public members must exist for a defined consumer need.
- Use business nouns and verbs from the approved project ontology in contract names, operation names, and public types. CRUD terms are valid when the business ontology uses them.
- Prefer compatible extension over breaking replacement.
- Breaking changes require impact analysis, Test Architect review, and Solution Architect approval.
- Keep contracts independent from internal implementation details.
- Do not leak persistence models, framework-specific runtime objects, or internal exceptions across boundaries.
- Component responses use the Ifx response shape: `Success: bool`, `ErrorsCollection: ErrorCollection`, and `FaultsCollection: FaultCollection`.
- `Success` reports whether the activity's required outcome was achieved. It may be true or false when faults are present; collection contents do not automatically set it.
- Document behavior, invariants, failure modes, version expectations, and compatibility constraints.
- Update the Surface Area when a public capability changes.

## Contract publication before service implementation

For each Manager, Engine and Access component, implement its `.Contract` project before its `.Service` project. Reuse an already published contract when it meets the approved design. Apply this order per component and dependency. Unrelated contracts and design work can proceed concurrently.

1. The owning AA defines the approved interface, request and response types, semantics, version and compatibility in Detailed Design. The PM creates separate contract and service work items. The assigned Developer implements the contract under its approved plan. The contract must build without the service, storage implementation or another component's internals.
2. Build and verify the contract independently. Obtain the owning AA's review, TA acceptance of applicable independent contract checks and required [work acceptance](../../software-delivery-governance/work/work-acceptance.md) for this scope. Verify that a consumer can resolve and compile against the artifact in isolation. Exercise runtime behavior with the real service later.
3. The authorized suite build publishes the approved revision to the suite's local package feed or equivalent approved local artifact source. Record the artifact identity, version, source revision, digest, retrieval address and verification receipt in the [Surface Area](../../software-delivery-governance/artifacts/surface-area.md) through the Scribe. Verify retrieval and digest. A draft interface, local build alone or empty project cannot satisfy this dependency.
4. The PM can now dispatch provider service implementation and eligible consumers in parallel. Each service requires its own published contract and the published contracts it uses. Bind assignments to resolved revisions and digests under the [package standard](../verification-and-delivery/package-and-dependency-management.md). Reference the provider's contract through the approved call path. Never reference its service implementation or copy its types.
5. Track contract publication separately from service readiness. Require independent integration evidence against the actual service and the same contract before accepting the interaction or releasing it. A simulator or test double can support isolated work only. This gate preserves the separate [IFX migration prerequisites](../../software-delivery-governance/workflows/ifx-reuse-escalation.md).

For example, once the Manager and Access contracts are published, the Manager Developer can implement calls to Access while the Access Developer builds its service. An independent Test Developer can exercise the Manager with an approved substitute. Keep the real Manager-to-Access integration pending until both services are available.

Publish a changed contract as a new immutable revision. Trace affected consumers, reassess compatibility and pause assignments whose approved inputs change or become invalid. Invalidate affected checkpoints and evidence. Reapprove the plan and verify the replacement binding before resuming. Repeat affected tests before acceptance. Keep valid consumers of an unchanged supported revision running.

## Review questions

- Is the contract the smallest stable surface that satisfies the requirement?
- Do its nouns and verbs match the approved business ontology?
- Does it preserve ownership boundaries?
- Can internal implementation change without breaking consumers?
- Are nullability, cancellation, error, and version semantics explicit?
