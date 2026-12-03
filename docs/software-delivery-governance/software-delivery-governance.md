---
title: Software Delivery Governance
address: governance/software-delivery
type: governance
owner: agent/ceo
status: active
aliases: [software-delivery-governance]
tags: [governance, software-delivery-governance]
version: 2.3.0
last_updated: 2026-12-03
---

# Software Delivery Governance

> [!abstract] Purpose
> Defines authority, ownership, orchestration, artifact governance, communication, validation, recovery, and delivery workflows for the software delivery system.

## Principles
- core-principles
- governance-invariants

## Roles
- ceo
- enterprise-architect
- product-owner
- project-manager
- [Governance Auditor](roles/governance-auditor.md)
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

## Artifacts
- artifact-lifecycle
- revision-model
- change-sets
- decision-records
- provenance-and-dependency-graph
- surface-area

## Work and Messaging
- work-items
- work-lifecycle
- work-acceptance
- work-sequencing
- conflicting-work
- messaging-model
- message-lifecycle
- active-message-queue

## Validation and Workflows
- governance-validation
- rebirth-test
- requirement-change
- implementation
- cross-component-reuse
- ifx-reuse-escalation
- clone-detection
- verification
- release
- production-feedback

## Related Systems
- the-method
- implementation-standards


## Integrity

- [Runtime enforcement](work/agent-work-procedure.md#runtime-enforcement), [recovery configuration](infrastructure/agent-recovery.md#recovery-policy) and [operational qualification](validation/integration-requirements.md#qualification-evidence) govern suite readiness.
- [Logical Software Integrity](validation/logical-software-integrity.md) defines machine-enforceable Change Set gates.
- [LSI integration requirements](validation/integration-requirements.md) records follow-up contracts for `vc.Agentic` and `vc.Ifx`.
