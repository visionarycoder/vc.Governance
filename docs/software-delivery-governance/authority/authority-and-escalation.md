---
title: Authority and Escalation
address: governance/authority/escalation
type: governance
owner: agent/ceo
status: active
aliases: [authority-and-escalation]
tags: [authority-and-escalation, governance]
version: 1.6.0
last_updated: 2026-12-04
---

# Authority and Escalation

Escalate to the lowest authority that owns the disputed decision.
```text
Missing, disputed or expired ownership -> CEO
PM stall -> Governance Auditor -> suite supervisor, direct notice to CEO
Auditor unavailable or compromised -> suite supervisor -> CEO
System Design submission -> EA, reserved or escalated decisions -> CEO
Business priority -> PO, strategic conflict -> CEO
DevOps Developer -> DevOps Architect
Security or privacy concerns -> Security Architect, unresolved risk -> CEO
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

After handoff, technology needs follow the standard escalation path through the AA for component work, TA for test work, DevOps Architect for delivery work or Security Architect for security work, then through the SA to the EA. For a blocking technology decision, the EA's response target is one hour. The PM reminds the EA at 30 minutes; if there is no response within one hour, escalate to the CEO. A response that identifies work in progress or a need for CEO direction counts as a response; the PM tracks the decision to resolution under the standard escalation path. Once a decision becomes necessary, pause only the affected work; unrelated work may continue. The EA maintains suite-level technology guidance. The SA and AA apply that guidance in design. During code review, the EA validates implementation conformance with technology decisions but does not make component-level technology selections.

Use the [independent approval procedure](../../the-method/system-design/design-validation.md#completion) for System Design. The same EA response clock applies. The CEO can appoint a [temporary agent](ownership.md#ceo-defined-ad-hoc-agents) to fill an ownership gap. The general conflict paths above still apply to non-technology decisions. Conflicting implementations must not be used to resolve authority disputes. The authority decides first; implementation follows.

Once development starts, persistently addressed agents handle all work, approvals, and escalations within their assigned authority. The PM tracks delivery escalations. Audit and supervisor alerts reach the CEO independently of the PM.
