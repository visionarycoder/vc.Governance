---
title: Authority and Escalation
address: governance/authority/escalation
type: governance
owner: agent/ceo
status: active
aliases: [authority-and-escalation]
tags: [authority-and-escalation, governance]
version: 1.2.0
last_updated: 2026-12-01
---

# Authority and Escalation

Escalate to the lowest authority that owns the disputed decision.
```text
Dev conflict -> AA
AA <-> AA -> SA
AA <-> TA -> SA
PO <-> PM <-> SA -> Implementation Leadership Council
Unresolved Leadership Council conflict -> CEO
Technology gap: Dev -> AA -> SA -> EA -> CEO (when CEO direction is needed)
EA <-> SA dispute about a technology choice -> CEO
```

The EA owns the suite technology guidance. When a technology choice is needed, the EA presents the requirement and decision to the CEO. The CEO defines the technology direction; the EA records the selection and updates the guidance. A technology gap may remain open until a real design or implementation decision depends on it. Once that decision point is reached, pause only the affected work until the guidance is resolved; unrelated work may continue.

The general conflict paths above still apply to non-technology decisions. Conflicting implementations must not be used to resolve authority disputes. The authority decides first; implementation follows.

Once development starts, long-running agents handle all work, approvals, and escalations within their assigned authority. Route an escalation to the human operator only when it requires CEO authority, including a dispute the Implementation Leadership Council cannot resolve. The PM tracks the escalation and its disposition through the governed messaging infrastructure.
