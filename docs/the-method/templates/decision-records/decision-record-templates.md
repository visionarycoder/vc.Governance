---
address: templates/decision-records
type: index
title: Decision Record Templates
aliases: [decision-record-templates]
tags: [decision, decision-record-templates, record]
owner: agent/sa
status: active
version: 1.0.1
last_updated: 2027-01-02
---

# Decision Record Templates

These templates record durable decisions under the authority model defined by the software delivery governance specification.

> [!IMPORTANT]
> A template never grants authority. The designated owner and governance hierarchy determine who may make and approve a decision.

## Templates

- [General Decision Record](decision-record.md)
- [Architecture Decision](architecture-decision.md)
- [Component Design Decision](component-design-decision.md)
- [Requirement Interpretation Decision](requirement-interpretation-decision.md)
- [Cross-Component Decision](cross-component-decision.md)
- [Contract Change Decision](contract-change-decision.md)
- [Verification Decision](verification-decision.md)
- [Project Planning Decision](project-planning-decision.md)
- [Conflict Resolution Decision](conflict-resolution-decision.md)
- [CEO Override Decision](ceo-override-decision.md)
- [Technology Decision](technology-decision.md)
- [Build Validation Decision](build-validation-decision.md)

## Related decision

- [Prohibited repository folder](common-folder-ban.md)

## Rules

- Significant decisions that affect another agent, authoritative artifact, implementation constraint, or future work must be durable.
- Use the most specific template that matches the decision.
- Record globally addressed inputs and affected artifacts.
- Record superseded decisions instead of rewriting history.
- Resolve ownership and authority before approval.
