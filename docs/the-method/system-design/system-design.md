---
title: System Design
aliases: [The Method - System Design, SA Method, system-design]
tags: [architecture, design, method/system-design, solution-architect, system, system-design, vbd]
address: method/system-design
owner: agent/sa
status: active
version: 1.1.0
last_updated: 2026-12-01
---
# System Design

> [!role]
> The Solution Architect owns this process. Its output defines the system decomposition and the constraints passed to Application Architects and the Project Manager.

## Inputs
- Approved requirements owned by the Product Owner.
- Applicable EA technology guidance and any recorded suite-specific technology decisions.
- Existing System Design.
- Existing component contracts and Surface Area.
- Current ontology and architectural decisions.

## Process
1. requirements-analysis
2. volatility-analysis
3. identify technology constraints from the applicable EA guidance; raise a missing choice to the EA only when the design needs that choice
4. decomposition
5. structure
6. composition
7. design-validation

## Outputs
- Updated System Design.
- Component boundaries and responsibilities.
- Required component interactions.
- System-level constraints and quality requirements.
- Applicable technology choices and major-version constraints for AAs.
- Any technology decision needed before affected design or implementation can continue.
- Identified impacted components and Application Architects.
- Information sufficient for the PM to perform Project Design.

> [!constraint]
> The SA defines the system decomposition. Application Architects do not independently redefine it. The SA follows EA technology guidance and does not select a new suite technology.
