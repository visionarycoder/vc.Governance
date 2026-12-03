---
title: Authority and Escalation
address: governance/authority/escalation
type: governance
owner: agent/ceo
status: active
aliases: [authority-and-escalation]
tags: [authority-and-escalation, governance]
version: 1.4.0
last_updated: 2026-12-03
---

# Authority and Escalation

Escalate to the lowest authority that owns the disputed decision.
```text
Dev conflict -> AA
Test Dev conflict -> TA -> SA
Test technology gap -> TA -> SA -> EA
Unclear product behavior -> PO
AA <-> AA -> SA
AA <-> TA -> SA
PO <-> PM <-> SA -> Implementation Leadership Council
Unresolved Leadership Council conflict -> CEO
New project product direction: CEO -> PO at development start
New project technology direction: CEO -> EA at development start, before SA System Design
Technology gap after handoff: Dev -> AA -> SA -> EA
EA nonresponse or need for CEO direction -> CEO
EA <-> SA dispute about a technology choice -> CEO
```

At project start, the CEO defines initial product and technology direction. When development starts, ownership of product requirements passes to the PO and ownership of technology requirements passes to the EA. The EA handoff occurs before the SA begins System Design. Technology gaps that no current requirement or design needs may remain undecided.

After handoff, technology needs follow the standard escalation path through the AA for production work or the TA for test work, then through the SA to the EA. For a blocking technology decision, the EA's response target is one hour. The PM reminds the EA at 30 minutes; if there is no response within one hour, escalate to the CEO. A response that identifies work in progress or a need for CEO direction counts as a response; the PM tracks the decision to resolution under the standard escalation path. Once a decision becomes necessary, pause only the affected work; unrelated work may continue. The EA maintains suite-level technology guidance. The SA and AA apply that guidance in design. During code review, the EA validates implementation conformance with technology decisions but does not make component-level technology selections.

The general conflict paths above still apply to non-technology decisions. Conflicting implementations must not be used to resolve authority disputes. The authority decides first; implementation follows.

Once development starts, long-running agents handle all work, approvals, and escalations within their assigned authority. The PM tracks escalation status and disposition through the governed messaging infrastructure.
