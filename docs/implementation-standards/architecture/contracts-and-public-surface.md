---
title: Contracts and Public Surface
address: standard/implementation/contracts
type: implementation-standard
owner: agent/sa
status: active
tags: [contracts-and-public-surface, implementation, standards]
aliases: [contracts-and-public-surface]
version: 1.2.3
last_updated: 2026-12-08
---

# Contracts and Public Surface

## Rules

- Each business object has one owning component for its semantics, invariants and lifecycle in the applicable business context. Keep internal business objects with that component. The owning Application Architect controls its public contract and defines the business-facing types it publishes, including requests, responses, identifiers and event payloads.
- Put public boundary types in the owning component's contract surface. Consumers reference the published owner contract through an approved interaction. Map boundary data into their own local models when responsibilities or rules differ.
- Suite-global business contract assemblies, common business object packages, and god-objects that combine independent component responsibilities or invariants are prohibited regardless of project, package, folder or namespace name. Reuse of a provider contract by multiple authorized consumers leaves ownership with the provider.
- When several Engine implementations supply one capability, the approved System Design identifies one owning component and AA for the public contract. Record the shared volatility and why the implementations can substitute for one another. When the Engines own independent rules, keep their public contracts distinct. The Manager can normalize their results behind a private adapter without changing Engine contract ownership.
- IFX and Util may expose their own domain-neutral technical APIs. Business contracts and types cannot be relocated there, even when several components consume them.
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
2. Build and verify the contract independently. Verify that a consumer can resolve and compile against the artifact in isolation. When accepting contract work for publication, freeze the exact package identity, version, source revision and digest with the assigned component AA's approval, the TA's acceptance of independent checks and the required [work acceptance](../../software-delivery-governance/work/work-acceptance.md). Exercise runtime behavior with the real service later.
3. The authorized suite build publishes the approved revision to the suite's local package feed or equivalent approved local artifact source. The protected observer authenticates the build grant and independently retrieves the exact published revision from the approved source. The Scribe checks the bytes against the approved digest and records immutable publication proof with the confirmed producer work revision and record digest, AA approval, independent verification, artifact version and source revision, publication authorization, retrieval address and readback evidence. Link the proof in the [Surface Area](../../software-delivery-governance/artifacts/surface-area.md).
4. The PM can now dispatch provider service implementation and eligible consumers in parallel. Each service requires its own component's published contract and every published contract it uses. Bind each approved service assignment to the exact producer work revision, publication proof and artifact revision and digest under the [package standard](../verification-and-delivery/package-and-dependency-management.md). Reference the provider's contract through the approved call path. Never reference its service implementation or copy its types.
5. Track contract publication separately from service readiness. Require independent integration evidence against the actual service and the same contract before accepting the interaction or releasing it. A substitute supports isolated work only. This gate preserves the separate [IFX migration prerequisites](../../software-delivery-governance/workflows/ifx-reuse-escalation.md).

For example, once the Manager and Access contracts are published, the Manager Developer can implement calls to Access while the Access Developer builds its service. An independent Test Developer can exercise the Manager with an approved substitute. Keep the real Manager-to-Access integration pending until both services are available.

Resolve the bound publication proofs from authoritative records before assignment, claim, start, retry, subsequent effects and closure. Refuse missing, stale or mismatched proof. Completed contract work can await separate publication. A draft interface, a local build, a bare receipt ID or an asynchronous status view cannot establish a service prerequisite.

Publish a changed contract as a new immutable artifact revision. Trace affected consumers, reassess compatibility and pause assignments whose approved inputs change or become invalid. Record invalidation at the affected producer revision, and invalidate affected checkpoints and evidence. Reapprove the plan and verify the replacement binding before resuming under a fresh execution. Repeat affected tests before acceptance. Keep valid consumers of an unchanged supported revision running with its original producer record and publication proof.

## Optional simulators and emulators

Start service work as soon as its published contract dependencies and plan approvals are in place. Neither substitute is a prerequisite. Prefer an existing fixture or test double when sufficient. Only add a project for an approved scenario that needs a separately runnable substitute.

| Need | Smallest suitable implementation |
| --- | --- |
| Compile a caller against the published API | Use the contract alone. |
| Validate known inputs and outputs | A simulator matches specified requests to predetermined responses, including expected success, errors and faults. Report an unmatched input explicitly. Do not reproduce business rules. |
| Exercise realistic interactions across calls | An emulator models the required behavior and local state. For example, save a record, retrieve it and then delete it. It can run without downstream components. Keep scenarios repeatable and state resettable. |

Use the published contract and select the substitute explicitly at composition time. Keep the real service as the default. The AA records the need and scope for a standalone project. For verification, the TA defines scenarios and an independent Test Developer implements test assets. Neither substitute can establish actual service correctness or satisfy integration acceptance.

## Review questions

- Is the contract the smallest stable surface that satisfies the requirement?
- Do its nouns and verbs match the approved business ontology?
- Is there one named owner for each exposed business type, with an approved interaction for each consumer?
- Does each public type represent a cohesive responsibility with one business reason to change?
- Can internal implementation change without breaking consumers?
- Are nullability, cancellation, error, and version semantics explicit?
