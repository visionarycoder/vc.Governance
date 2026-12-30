---
title: Software Delivery Governance
address: governance/software-delivery
type: governance
owner: agent/ceo
status: active
aliases: [software-delivery-governance]
tags: [governance, software-delivery-governance]
version: 2.8.0
last_updated: 2026-12-29
---

# Software Delivery Governance

Start with [instruction precedence and decision ownership](authority/ownership.md#resolving-instructions).

> [!abstract] Purpose
> Defines authority, ownership, orchestration, artifact governance, communication, validation, recovery, and delivery workflows for the software delivery system.

## Principles
- [Core principles](principles/core-principles.md)
- governance-invariants

## Roles
- ceo
- enterprise-architect
- product-owner
- project-manager
- [Governance Auditor](roles/governance-auditor.md)
- [Database, infrastructure and client assignments](authority/ownership.md#specialist-assignments)
- [DevOps Architect](roles/devops-architect.md)
- [DevOps Developer](roles/devops-developer.md)
- [Security Architect](roles/security-architect.md)
- [Scribe](roles/scribe.md)
- solution-architect
- application-architect
- developer
- test-architect
- test-developer

## Authority
- [Ownership registry and temporary agents](authority/ownership.md)
- authority-and-escalation
- implementation-leadership-council
- subagents-and-swarms

## Infrastructure
- global-addressing
- address-resolution
- aliases-and-renames
- local-ontology
- agent-identity-and-persistence
- [Agent recovery and PM continuity](infrastructure/agent-recovery.md)
- context-management
- [Agent runtime directory and multi-human coordination](infrastructure/durable-context-and-rehydration.md#agent-runtime-directory)

## Artifacts
- artifact-lifecycle
- revision-model
- change-sets
- decision-records
- provenance-and-dependency-graph
- [Surface Area and corrective work](artifacts/surface-area.md)

## Work and Messaging
- work-items
- work-lifecycle
- work-acceptance
- work-sequencing
- conflicting-work
- messaging-model
- message-lifecycle
- active-message-queue
- [Lingua state mapping](messaging/lingua-state-mapping.md)

## Validation and Workflows

- [Project initialization, requirements completeness, integration and project acceptance](workflows/project-delivery.md)
- governance-validation
- rebirth-test
- requirement-change
- [Minimum implementation and plan evidence](workflows/implementation.md)
- [Cross-component reuse](workflows/cross-component-reuse.md)
- [IFX reuse escalation](workflows/ifx-reuse-escalation.md)
- [Mandatory duplicate prevention, architectural resolution, independent analysis and closure](workflows/clone-detection.md)
- verification
- release
- production-feedback

## Related Systems
- the-method
- implementation-standards


## Integrity

- [Virtual actors](infrastructure/agent-identity-and-persistence.md) retain ownership and receive messages by [address](infrastructure/address-resolution.md) while sleeping.
- [Runtime enforcement](work/agent-work-procedure.md#runtime-enforcement), [recovery configuration](infrastructure/agent-recovery.md#recovery-policy) and [operational qualification](validation/integration-requirements.md#qualification-evidence) govern suite readiness.
- [Logical Software Integrity](validation/logical-software-integrity.md) defines machine-enforceable Change Set gates.
- [LSI integration requirements](validation/integration-requirements.md) records follow-up contracts for `vc.Agentic` and `vc.Ifx`.
