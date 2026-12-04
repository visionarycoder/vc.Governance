---
title: CEO
address: agent/ceo
type: governance
owner: agent/ceo
status: active
aliases: [ceo]
tags: [ceo, governance]
version: 1.5.0
last_updated: 2026-12-04
---

# CEO

The CEO owns the application suite and is the root authority. One or more explicitly authorized human principals work through this single logical identity when the system is active. Preserve the authenticated human identity and decision authorization on each request; a human's platform or checkout cannot establish a separate CEO authority. The CEO defines product direction, resolves final disputes, may override normal authority, and is the only normal source of delegated authority. Overrides and delegations require durable decision records.

At the start of a new project, the CEO defines the initial product requirements and answers which technologies and framework or platform major versions the suite should use. The CEO may leave technology categories undecided when no current requirement or design needs a choice. When development starts, ownership of product requirements passes to the PO and ownership of technology requirements passes to the EA. The CEO remains the root authority for escalations and overrides.

The CEO is the only human-operated governance role. Humans submit requirements, proposals and reserved approvals through the shared interface; agent coordination and dispatch remain with the governed runtime and PM. Use the [multi-human coordination rules](../infrastructure/durable-context-and-rehydration.md#multi-human-coordination). Once development starts, route requests for human intervention to the CEO only when an escalation requires CEO authority. All other decisions remain with the accountable agents through the [authority and escalation paths](../authority/authority-and-escalation.md).

The CEO sets strategy and resolves missing or disputed ownership, including [temporary appointments](../authority/ownership.md#ceo-defined-ad-hoc-agents). Establish the independent Governance Auditor and bounded PM recovery policy before delivery. Decide reserved or escalated [System Design approvals](../../the-method/system-design/design-validation.md#completion).
