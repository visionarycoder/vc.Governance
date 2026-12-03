---
title: LSI Integration Requirements
address: governance/validation/lsi-integration-requirements
type: governance
owner: agent/ceo
status: active
aliases: [lsi-integration-requirements]
tags: [governance, integration, integrity]
version: 1.5.0
last_updated: 2026-12-03
---

# LSI Integration Requirements

## Responsibilities

| Owner | Responsibility |
| --- | --- |
| vc.Governance | Defines assignment, authority, workflow, LSI schema, pause and escalation rules, and acceptance criteria. Its validator checks manifest consistency. |
| vc.Agentic | Supplies reusable instructions for agents to load the adopted Governance procedure, maintain trace links, report findings, stop at correction bounds, and request review. Skills direct agents to evidence held by the consuming project. |
| Application suite and its PM harness | Host the agents and control project records across selected stores. Route Markdown, status and ownership registry writes through the suite Scribe and retain independent harness evidence. Pin the Governance revision and LSI schema per run. Bind actor, reviewer, role, run and delegation lineage to trusted dispatch records. Reconcile scope, invalidate stale checkpoints, pause and reassign work, verify reviewer independence and preserve the observed run ID, source revision, outcome and immutable evidence reference. Bind CI evidence to the authenticated verification run. |
| vc.Ifx | Supplies reusable framework capabilities and associated executable tests. When a project uses its build/test evidence tooling, retain revision-bound artifact hashes, reproducible results and failure syndromes. Introduce shared mechanisms only when justified across consumers and keep them in their VBD-owning projects. |

The application suite also hosts the [Governance Auditor](../roles/governance-auditor.md) and independent [recovery supervisor](../infrastructure/agent-recovery.md#pm-continuity) outside PM control. The harness checks the active PM generation on every consequential action. The supervisor is a suite service with bounded authority, never an alternate decision maker.

## Acceptance evidence

- Record the observed results of the [project startup exercise](../../ONBOARDING.md#exercise-the-configured-harness) in the consuming project.
- Exercise every [mandatory transition](logical-software-integrity.md#mandatory-development-gates) with independent evidence. One approved consumer Change Set passes Governance LSI validation and protected repository CI.
- A second identity independently verifies a change; self-verification is rejected.
- Tests cover forward and reverse requirement traceability.
- Changing a protected input without invalidating its checkpoint is rejected; invalidation pauses work until PM reassignment and verification rerun.
- An open blocker prevents the verified gate. Correction at its attempt bound escalates and remains blocked.
- Governance, Agentic, and Ifx retain separate ownership. This document does not authorize edits in the latter two repositories.

The Governance validator checks structure and consistency. Each consuming repository must bind its evidence to its authenticated CI provider and protected required checks.
