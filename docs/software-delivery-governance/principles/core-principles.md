---
title: Core Principles
address: governance/principles/core
type: governance
owner: agent/ceo
status: active
aliases: [core-principles]
tags: [core-principles, governance]
version: 1.4.0
last_updated: 2026-12-04
---

# Core Principles

1. Every governed entity has a globally unique stable address.
2. Every authoritative artifact has exactly one owner.
3. Ownership establishes accountability and modification authority.
4. Ownership cannot be delegated except by the CEO.
5. The PM centrally orchestrates authoritative work.
6. Delivery agents use PM-managed messaging. Audit evidence, supervisor recovery and direct CEO alerts remain independent of PM availability and control.
7. Agents consume only context required for current work.
8. Authoritative knowledge must survive complete loss of agent session history.
9. Independent verification is separated from production implementation.
10. Conflicting authoritative changes are prevented before implementation.
11. Every non-CEO agent retains a [persistent identity](../infrastructure/agent-identity-and-persistence.md) across on-demand activations. The human operator acts through the CEO role.
12. Once development starts, agents handle work, approvals, and escalations within their assigned authority. Only escalations requiring CEO authority go to the human operator.
13. Produce the smallest correct, maintainable implementation that meets approved requirements, preserves architectural integrity and maximizes suitable reuse. Apply this to production code, tests, infrastructure and generated output. Never use lines added, removed or retained as a productivity target or acceptance threshold. Follow the [implementation workflow](../workflows/implementation.md).

> [!important] Durability
> If all agent sessions and derived indexes are destroyed, authoritative artifacts must be sufficient to reconstruct the suite's meaning, ownership, decisions, relationships, current work, and operating agents.
