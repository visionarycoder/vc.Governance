---
title: The Method
aliases: [The Method Framework, Software Design Method, the-method]
tags: [agent-instructions, architecture, method, project-design, the-method, vbd]
address: method/the-method
owner: agent/sa
status: active
version: 1.1.1
last_updated: 2027-01-02
---
# The Method

> [!purpose]
> [Software Delivery Governance](../software-delivery-governance/software-delivery-governance.md) assigns authority. The Method describes how those owners analyze requirements, design the system and plan delivery.

## Framework

```text
Requirements
    ↓
System Design
    ↓
Detailed Design
    ↓
Project Design
    ↓
Governed Work Items
    ↓
Implementation and Verification
```

## Primary responsibilities

- The Solution Architect applies System Design.
- Application Architects apply Detailed Design within independently approved component boundaries.
- The Project Manager applies Project Design to organize and sequence implementation work.
- The Method never changes artifact ownership defined by governance.
- Method outputs are authoritative only after the approvals required by governance.

## Prime design directive

Decompose the system around volatility rather than feature/function grouping. Encapsulate likely areas of change behind stable boundaries. [^vbd]

## System Design sequence

1. [Requirements Analysis](system-design/requirements-analysis.md)
2. [Volatility Analysis](system-design/volatility-analysis.md)
3. [Decomposition](system-design/decomposition.md)
4. [Structure](system-design/structure.md)
5. [Composition](system-design/composition.md)
6. [Design Validation](system-design/design-validation.md)

## Project Design sequence

1. [Project Design](project-design/project-design.md)
2. [Activities and Dependencies](project-design/activities-and-dependencies.md)
3. [Effort Estimation](project-design/effort-estimation.md)
4. [Project Network](project-design/project-network.md)
5. [Scheduling and Risk](project-design/scheduling-and-risk.md)
6. PM creates and sequences governed work items.

## Related

- [System Design](system-design/system-design.md)
- [Detailed Design](application-design/detailed-design.md)
- [Component Internal Handler Pattern](project-design/service-implementation-handlers.md)
- [Cost Estimation](project-design/cost-estimation.md)
- [Critical Path Analysis](project-design/critical-path-analysis.md)
- [Project Tracking](project-design/project-tracking.md)
- [Risk Register](project-design/risk-register.md)
- [Project Manager Checklist](checklists/project-manager-checklist.md)
- [Solution Architect Checklist](checklists/solution-architect-checklist.md)
- [Acceptance Criteria Templates](templates/acceptance-criteria/acceptance-criteria-templates.md)
- [Software delivery governance specification](software-delivery-governance-specification.md)
- [Project Ontology](ontology.md)
- [Surface Area](../software-delivery-governance/artifacts/surface-area.md)

## Decision Records

- [Decision Record Templates](templates/decision-records/decision-record-templates.md)

[^vbd]: Juval Lowy, *Software System Decomposition*, InformIT, describes The Method's design directive as decomposition based on volatility.
