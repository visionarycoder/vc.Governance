---
title: Detailed Design
aliases: [Application Design, AA Method, detailed-design]
tags: [application, application-architect, design, detailed-design, method/application-design]
address: method/application-design/detailed-design
owner: agent/aa
status: active
version: 1.5.2
last_updated: 2026-12-07
---
# Detailed Design

> [!role]
> The assigned Application Architect is the sole author and owner of the component's Detailed Design. The AA creates and revises it within the independently approved System Design.

## Inputs
- independently approved System Design, including applicable EA technology guidance.
- Published, PO-approved [ontology](../ontology.md) entries for the component's business domains.
- Assigned component boundary.
- Requirements relevant to the component.
- Existing contracts and Surface Area.

## AA instructions
1. Preserve the SA-defined component responsibility.
2. Follow the applicable EA technology choices and major-version constraints passed through the System Design.
3. Define the component's detailed structure and public contract shape. Cite the approved ontology entries for contract nouns, operation verbs and business rules by address, revision and digest. For applicable operations, specify internal handler interfaces, supported operation and type mappings, and unsupported-type outcomes in Detailed Design. Keep those mappings out of System Design.
4. Define implementation constraints for Developers, including technology guidance they must follow. When adding an activity diagram, follow the [Mermaid activity diagram standard](../../implementation-standards/verification-and-delivery/documentation-standards.md#activity-diagrams).
5. Prefer compatible contract extension before proposing a new major version.
6. Perform impact analysis for contract changes. Trace exact public request, result and event types to the [boundary type inventory](../system-design/structure.md#boundary-type-inventory) and identify their defining artifact, ownership and consumers.
7. Obtain required input from impacted Application Architects and the Test Architect. The assigned AA makes all changes to the Detailed Design.
8. If the design requires a technology choice that EA guidance does not resolve, route the need through the SA to the EA. Escalate to the CEO only when required. Do not assume or introduce the choice; the affected design waits until guidance is recorded.
9. Submit a specific Detailed Design revision, its approved System Design baseline, impact analysis, and required review evidence to the SA.

## SA conformance gate

After submission, the Solution Architect checks the revision against the approved System Design and verifies that the cited ontology entries still resolve to the published PO-approved revisions for the affected domains. The SA reconciles public types and project references with the approved ownership and interactions. The SA records approval or rejection, with findings and the applicable constraints. The SA does not draft, coauthor, or edit the Detailed Design.

If the SA rejects the submission, the AA refines the design and resubmits a new revision. Record how the new revision addresses prior findings. Repeat the review until a revision passes. The design remains pending throughout the cycle, and approval applies to the revision reviewed.

If a finding requires changing the approved System Design, route it through System Design governance. The AA then revises against the approved baseline. Follow the [existing escalation paths](../../software-delivery-governance/authority/authority-and-escalation.md) for disputes.

## Completion
The AA's design activity produces the submitted revision. Acceptance follows SA approval at the separate conformance gate. The AA then sends approved implementation needs to the PM for work orchestration.
