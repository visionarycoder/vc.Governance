---
title: Software Delivery Governance
address: governance/software-delivery
type: governance
owner: agent/ceo
status: active
aliases: [software-delivery-governance]
tags: [governance, software-delivery-governance]
version: 2.8.1
last_updated: 2027-01-02
---

# Software Delivery Governance

Start with [instruction precedence and decision ownership](authority/ownership.md#resolving-instructions).

> [!abstract] Purpose
> Defines authority, ownership, orchestration, artifact governance, communication, validation, recovery, and delivery workflows for the software delivery system.

## Principles
- [Core principles](principles/core-principles.md)
- [Governance Invariants](principles/governance-invariants.md)

## Roles
- [CEO](roles/ceo.md)
- [Enterprise Architect](roles/enterprise-architect.md)
- [Product Owner](roles/product-owner.md)
- [Project Manager](roles/project-manager.md)
- [Governance Auditor](roles/governance-auditor.md)
- [Database, infrastructure and client assignments](authority/ownership.md#specialist-assignments)
- [DevOps Architect](roles/devops-architect.md)
- [DevOps Developer](roles/devops-developer.md)
- [Security Architect](roles/security-architect.md)
- [Scribe](roles/scribe.md)
- [Solution Architect](roles/solution-architect.md)
- [Application Architect](roles/application-architect.md)
- [Developer](roles/developer.md)
- [Test Architect](roles/test-architect.md)
- [Test Developer](roles/test-developer.md)

## Authority
- [Role-Combination Waivers](authority/role-combination-waivers.md)
- [Role-Skill Capabilities](authority/role-skill-capabilities.md)
- [Ownership registry and temporary agents](authority/ownership.md)
- [Authority and Escalation](authority/authority-and-escalation.md)
- [Implementation Leadership Council](authority/implementation-leadership-council.md)
- [Subagents and Swarms](authority/subagents-and-swarms.md)

## Infrastructure
- [Global Addressing](infrastructure/global-addressing.md)
- [Address Resolution](infrastructure/address-resolution.md)
- [Aliases and Renames](infrastructure/aliases-and-renames.md)
- [Local Ontology](infrastructure/local-ontology.md)
- [Agent Identity and Persistence](infrastructure/agent-identity-and-persistence.md)
- [Agent recovery and PM continuity](infrastructure/agent-recovery.md)
- [Context Management](infrastructure/context-management.md)
- [Agent runtime directory and multi-human coordination](infrastructure/durable-context-and-rehydration.md#agent-runtime-directory)

## Artifacts
- [Status Records](artifacts/status-records.md)
- [Artifact Lifecycle](artifacts/artifact-lifecycle.md)
- [Revision Model](artifacts/revision-model.md)
- [Change Sets](artifacts/change-sets.md)
- [Decision Records](artifacts/decision-records.md)
- [Provenance and Dependency Graph](artifacts/provenance-and-dependency-graph.md)
- [Surface Area and corrective work](artifacts/surface-area.md)

## Work and Messaging
- [Agent Work Procedure](work/agent-work-procedure.md)
- [Work Items](work/work-items.md)
- [Work Lifecycle](work/work-lifecycle.md)
- [Work Acceptance](work/work-acceptance.md)
- [Work Sequencing](work/work-sequencing.md)
- [Conflicting Work](work/conflicting-work.md)
- [Messaging Model](messaging/messaging-model.md)
- [Message Lifecycle](messaging/message-lifecycle.md)
- [Active Message Queue](messaging/active-message-queue.md)
- [Lingua state mapping](messaging/lingua-state-mapping.md)

## Validation and Workflows
- [Framework adoption and upgrade](workflows/framework-adoption.md)
- [Project initialization, requirements completeness, integration and project acceptance](workflows/project-delivery.md)
- [Governance Validation](validation/governance-validation.md)
- [Rebirth Test](validation/rebirth-test.md)
- [Requirement Change](workflows/requirement-change.md)
- [Minimum implementation and plan evidence](workflows/implementation.md)
- [Cross-component reuse](workflows/cross-component-reuse.md)
- [IFX reuse escalation](workflows/ifx-reuse-escalation.md)
- [Mandatory duplicate prevention, architectural resolution, independent analysis and closure](workflows/clone-detection.md)
- [Verification](workflows/verification.md)
- [Release](workflows/release.md)
- [Production Feedback](workflows/production-feedback.md)

## Related Systems
- [The Method](../the-method/the-method.md)
- [Implementation Standards](../implementation-standards/implementation-standards.md)


## Integrity

- [Virtual actors](infrastructure/agent-identity-and-persistence.md) retain ownership and receive messages by [address](infrastructure/address-resolution.md) while sleeping.
- [Runtime enforcement](work/agent-work-procedure.md#runtime-enforcement), [recovery configuration](infrastructure/agent-recovery.md#recovery-policy) and [operational qualification](validation/integration-requirements.md#qualification-evidence) govern suite readiness.
- [Logical Software Integrity](validation/logical-software-integrity.md) defines machine-enforceable Change Set gates.
- [LSI integration requirements](validation/integration-requirements.md) records follow-up contracts for `vc.Agentic` and `vc.Ifx`.
