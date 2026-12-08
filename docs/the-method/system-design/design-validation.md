---
title: Design Validation
aliases: [Validate System Design, design-validation]
tags: [architecture, design, design-validation, method/system-design, system, validation]
address: method/system-design/design-validation
owner: agent/sa
status: active
version: 1.2.3
last_updated: 2026-12-07
---
# Design Validation

## Goal
Challenge the proposed design before implementation work is created.

## Validate

The SA runs these checks on the draft and records findings and evidence with the submitted revision. The independent approver repeats the checks against that exact revision.

- Every component boundary has a stated volatility rationale. Resolve the [boundary review findings](decomposition.md#review-boundary-choices).
- The design satisfies the approved requirements without rewriting them.
- The design's business nouns, verbs and rules resolve to the exact published [ontology entries](../ontology.md) approved by the PO for every business domain in scope. Resolve any gap that affects the design before approval.
- Changed responsibilities have deterministic owners.
- Verify [component ownership](../../implementation-standards/architecture/contracts-and-public-surface.md#rules) for each affected business contract and object against its volatility, publication boundary and approved consumer paths. Reject suite-global business contracts, business types or rules in IFX or Util, and objects that combine independent component responsibilities.
- Verify disposition of conflicting placement or sharing directives found in requirements, ontology, prompts or existing implementations. Resolve placement against approved architecture and use ontology citations for business meaning. Require an approved input decision when business requirements or ontology entries change.
- Review the [required System Design Mermaid diagrams](system-design.md#diagramming) against the written boundaries and interaction paths. Check that any activity diagrams follow the linked standard.
- Cross-component interactions are explicit. Reconcile the [boundary type inventory](structure.md#boundary-type-inventory) with the affected contracts and reject missing owners or competing definitions.
- Contract impacts are identified.
- Test Architect impact is identified.
- Existing Surface entries were considered before adding capability.
- The design minimizes ripple effects from anticipated change.
- Required Change Sets and decision records exist.

## Completion
The SA owns and submits System Design. The SA cannot approve its own revision. Before review, the PM records the exact revision, protected inputs, contributors and approval route. Apply the same gate to amendments.

- The EA normally approves or rejects the design against approved requirements, enterprise constraints, cross-component boundaries and the recorded review findings. The EA does not author the design or select component internals.
- The CEO may reserve a decision or require both approvals by durable direction. In the latter case both must approve the same revision. If the EA contributed to the design, cannot respond under the standard escalation clock or disputes remain unresolved, escalate to the CEO. Record any CEO substitution and reason. Silence never approves a design.
- Exclude contributors and their delegation lineage from approval. If a required approver is conflicted, block acceptance pending an independent authority designated by durable CEO decision. Ownership of an upstream requirement alone is not authorship of the submitted design.
- Obtain PO confirmation of product fit, TA testability findings, Security Architect impact assessment and affected AA and DevOps feasibility findings. Resolve blocking findings before approval. These reviews do not transfer ownership.

The PM checks independent recorded decisions, reviewer identities, evidence and the exact revision before downstream use. Return rejection to the SA with findings. A revision invalidates its approvals and affected downstream evidence. The SA retains conformance review of AA Detailed Design and TA verification design against the independently approved baseline.
