---
title: Authority and Escalation
address: governance/authority/escalation
type: governance
owner: agent/ceo
status: active
aliases: [authority-and-escalation]
tags: [authority-and-escalation, governance]
version: 1.3.0
last_updated: 2026-12-02
---

# Authority and Escalation

Escalate to the lowest authority that owns the disputed decision.
```text
Dev conflict -> AA
AA <-> AA -> SA
AA <-> TA -> SA
PO <-> PM <-> SA -> Implementation Leadership Council
Unresolved Leadership Council conflict -> CEO
New project product direction: CEO -> PO at development start
New project technology direction: CEO -> EA at development start
Technology gap after handoff: Dev -> AA -> SA -> EA
EA nonresponse or need for CEO direction -> CEO
EA <-> SA dispute about a technology choice -> CEO
```

At project start, the CEO defines initial product and technology direction. When development starts, ownership of product requirements passes to the PO and ownership of technology requirements passes to the EA. Technology gaps that no current requirement or design needs may remain undecided.

After handoff, technology needs follow the standard escalation path from the developer through the AA and SA to the EA. If the EA does not respond within the governed response period, or CEO direction is needed, escalate to the CEO. Once a decision becomes necessary, pause only the affected work; unrelated work may continue. The EA maintains suite-level technology guidance. The SA and AA apply that guidance in design and review; the EA does not participate in individual component code reviews.

The general conflict paths above still apply to non-technology decisions. Conflicting implementations must not be used to resolve authority disputes. The authority decides first; implementation follows.

Once development starts, long-running agents handle all work, approvals, and escalations within their assigned authority. The PM tracks escalation status and disposition through the governed messaging infrastructure.
