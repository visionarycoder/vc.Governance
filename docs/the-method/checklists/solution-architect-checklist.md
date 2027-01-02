---
title: Solution Architect Checklist
address: checklist/solution-architect
artifact-type: checklist
owner: agent/sa
aliases: [solution-architect-checklist]
tags: [checklist, solution-architect-checklist]
status: active
version: 1.5.3
last_updated: 2027-01-02
---

# Solution Architect Checklist

> [!purpose]
> Execution gates for the Solution Architect when applying the-method and producing or changing system-design.

## Requirements Analysis

- [ ] Applicable requirements are identified.
- [ ] Requirement ambiguity is routed to the Product Owner.
- [ ] Reference PO decisions for requirement interpretations and approved ontology revisions.
- [ ] Business intent is preserved without introducing unapproved requirements.
- [ ] Record and resolve conflicting placement directives through [requirements analysis](../system-design/requirements-analysis.md) before approving affected design.

## Volatility Analysis

- [ ] Potential areas of change are identified.
- [ ] Volatility is distinguished from ordinary implementation variability.
- [ ] Volatility findings are documented before decomposition.
- [ ] The decomposition isolates expected change where practical.

## System Decomposition

- [ ] System responsibilities are identified.
- [ ] Component boundaries follow the approved decomposition.
- [ ] Manager, Engine, Access, Contracts, IFX, and Util boundaries follow application-suite architecture rules where applicable.
- [ ] Cross-component calls follow the closed call hierarchy (Client → Manager; Manager → Engine/Access; Engine → Access; Manager ↔ Manager only via the message bus with the caller as a virtual client).
- [ ] Cross-component calls use approved contracts and preserve implementation boundaries.
- [ ] Util components are named `Suite.Util.<Capability>`, contain no business-related content, and have a durable Application Architect and developer agent.
- [ ] Cross-component coupling is minimized.
- [ ] Each business contract and object has a named component owner, one cohesive responsibility, and approved consumer paths for its public surface.
- [ ] Apply [IFX scope](../../implementation-standards/architecture/architecture-and-vbd-boundaries.md#ifx-scope) to technical extraction candidates.
- [ ] Components do not duplicate responsibilities without an explicit decision.

## System Design

- [ ] system-design is updated.
- [ ] Component responsibilities are documented.
- [ ] Component interactions are documented and match the [required Mermaid diagrams](../system-design/system-design.md#diagramming).
- [ ] Required contracts are identified.
- [ ] Surface Area impacts are identified.
- [ ] Quality attributes are addressed.
- [ ] Suite-wide development and code-quality constraints are defined. Leave handler interfaces, dispatch maps and DI registration to the component team.
- [ ] Review the TA verification design for System Design conformance.

## Impact Analysis

- [ ] Changed artifacts are identified by global address.
- [ ] Impacted contracts are identified.
- [ ] Impacted Surface Area entries are identified.
- [ ] For [IFX reuse](../../software-delivery-governance/workflows/ifx-reuse-escalation.md), record the affected components and System Design impact. Issue migration guidance to their AAs only after verified IFX availability.
- [ ] Test Architect impact is identified.
- [ ] Downstream dependencies are identified.
- [ ] Required Change Sets are identified or created through the governed process.

## Review and Approval

- [ ] Required Application Architect reviews are complete.
- [ ] Test Architect review is complete when verification is affected.
- [ ] Product Owner is involved when requirement meaning or observable product behavior changes.
- [ ] Architectural decisions are persisted as decision records.
- [ ] Contract breaking changes have explicit SA approval.
- [ ] The proposed design is internally consistent.

## Ready for Project Design

- [ ] Submit the exact design revision to the [independent approval gate](../system-design/design-validation.md#completion). The PM confirms all required EA or CEO decisions before use.

- [ ] The design is sufficiently defined for the Project Manager to derive activities.
- [ ] Work boundaries can be identified without the PM inventing architecture.
- [ ] Dependencies relevant to sequencing are documented.
- [ ] Known risks and constraints are documented.
- [ ] Ownership of affected authoritative artifacts is deterministic.

## Stop Conditions

> [!warning]
> Stop and escalate instead of inventing an answer when any condition below is true.

- [ ] Requirement meaning is unresolved.
- [ ] Required artifact ownership cannot be resolved.
- [ ] Two authorities claim conflicting ownership.
- [ ] A proposed design violates an approved requirement.
- [ ] A cross-component conflict cannot be resolved by the affected Application Architects.
- [ ] Verification and implementation authorities disagree and the conflict cannot be resolved directly.
- [ ] A required CEO or Product Owner decision is missing.

## Related

- [The Method](../the-method.md)
- [System Design](../system-design/system-design.md)
- [Requirements Analysis](../system-design/requirements-analysis.md)
- [Volatility Analysis](../system-design/volatility-analysis.md)
- [Decomposition](../system-design/decomposition.md)
- [Structure](../system-design/structure.md)
- [Composition](../system-design/composition.md)
- [Design Validation](../system-design/design-validation.md)
- [Architecture Decision](../templates/decision-records/architecture-decision.md)
- [Cross-Component Decision](../templates/decision-records/cross-component-decision.md)
- [Contract Change Decision](../templates/decision-records/contract-change-decision.md)
