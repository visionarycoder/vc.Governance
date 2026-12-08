---
title: System Design
aliases: [The Method - System Design, SA Method, system-design]
tags: [architecture, design, method/system-design, solution-architect, system, system-design, vbd]
address: method/system-design
owner: agent/sa
status: active
version: 1.5.2
last_updated: 2026-12-07
---
# System Design

> [!role]
> The Solution Architect owns this process. Its output defines the system decomposition and the constraints passed to Application Architects and the Project Manager.

## Inputs

- Approved requirements owned by the Product Owner.
- A published, PO-approved [ontology](../ontology.md) for every business domain in scope. The PM confirms the design prerequisite before assignment.
- Applicable EA technology guidance and any recorded suite-specific technology decisions.
- Existing System Design.
- Existing component contracts and Surface Area.
- Current architectural decisions.

## Process

1. Apply [requirements analysis](requirements-analysis.md) using the published project ontology. Resolve conflicting placement directives before submitting affected design for approval.
2. volatility-analysis
3. identify technology constraints from applicable EA guidance; raise a missing choice to the EA only when the design needs it
4. apply approved terms and relationships to component responsibilities and contracts. Submit proposed ontology changes through the PM for PO decision
5. decomposition
6. structure, including component boundaries and the internal-handler approach
7. composition
8. Add or update the [System Design diagrams](#diagramming).
9. Submit the exact revision for [independent System Design approval](design-validation.md#completion) before downstream use.

## Diagramming

Include at least one fenced `mermaid` diagram in every System Design. Show the relevant component boundaries and approved or proposed interaction paths, including external dependencies when they affect the design. Use the same component names and interaction directions as the design. Split dense diagrams by relationship or view. Keep implementation details in Detailed Design.

When showing activities, follow the [activity diagram standard](../../implementation-standards/verification-and-delivery/documentation-standards.md#activity-diagrams).

## Outputs

- Updated System Design citing approved ontology entries by address, revision and digest. Record any outstanding proposals and their affected scope.
- Component boundaries and responsibilities, including each affected business contract and object's owner, associated volatility, and approved consumer interactions.
- Required component interactions and the Mermaid diagrams that show them.
- System-level constraints and quality requirements.
- Applicable technology choices and major-version constraints for AAs.
- Component responsibilities and externally visible interactions. Handler mappings belong in Detailed Design.
- Any technology decision needed before affected design or implementation can continue.
- Identified impacted components and Application Architects.
- Information sufficient for the PM to perform Project Design.

> [!constraint]
> The SA defines the system decomposition. Application Architects do not independently redefine it. The SA follows EA technology guidance and does not select a new suite technology.
