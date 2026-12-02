---
title: System Design
aliases: [The Method - System Design, SA Method, system-design]
tags: [architecture, design, method/system-design, solution-architect, system, system-design, vbd]
address: method/system-design
owner: agent/sa
status: active
version: 1.2.0
last_updated: 2026-12-02
---
# System Design

> [!role]
> The Solution Architect owns this process. Its output defines the system decomposition and the constraints passed to Application Architects and the Project Manager.

## Inputs

- Approved requirements owned by the Product Owner.
- Basic project ontology established during requirements gathering.
- Applicable EA technology guidance and any recorded suite-specific technology decisions.
- Existing System Design.
- Existing component contracts and Surface Area.
- Current ontology and architectural decisions.

## Process

1. requirements-analysis, including a basic project ontology
2. volatility-analysis
3. identify technology constraints from applicable EA guidance; raise a missing choice to the EA only when the design needs it
4. refine ontology terms and relationships needed for component responsibilities and contracts; route business-meaning changes to the PO
5. decomposition
6. structure, including component boundaries and the internal-handler approach
7. composition
8. design-validation

## Outputs

- Updated System Design and project ontology.
- Component boundaries and responsibilities.
- Required component interactions.
- System-level constraints and quality requirements.
- Applicable technology choices and major-version constraints for AAs.
- Handler responsibilities and component operation surfaces; detailed handler placement follows the shared handler standard.
- Any technology decision needed before affected design or implementation can continue.
- Identified impacted components and Application Architects.
- Information sufficient for the PM to perform Project Design.

> [!constraint]
> The SA defines the system decomposition. Application Architects do not independently redefine it. The SA follows EA technology guidance and does not select a new suite technology.
