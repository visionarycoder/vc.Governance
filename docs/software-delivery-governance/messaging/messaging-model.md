---
title: Messaging Model
address: governance/messaging/messaging-model
type: governance
owner: agent/pm
status: active
aliases: [messaging-model]
tags: [governance, messaging-model]
version: 1.4.2
last_updated: 2026-12-15
---

# Messaging Model

Delivery agents communicate through PM-managed messaging. Independent audit observations, supervisor recovery requests and CEO alerts travel over the separate [continuity route](../infrastructure/agent-recovery.md#pm-continuity) even when PM messaging fails. The PM owns oversight of agent communications, maintains recipient routing and the active queue, tracks outstanding requests and responses, and follows up on blocked or undeliverable messages. Each recipient retains authority over its decisions.

Messages exchange information, questions, clarifications, notifications, negotiation, challenges, escalations, and work requests. Messages cannot independently authorize new work or artifact modification. The PM tracks escalations through the [authority and escalation paths](../authority/authority-and-escalation.md).

Send to the [logical address](../infrastructure/address-resolution.md) through the [durable queue](active-message-queue.md). Apply the [message lifecycle](message-lifecycle.md) across runtime changes. Preserve the independent continuity route even when delivery agents are sleeping.

The project selects its message representation in the applicable delivery configuration. When the project selects Lingua, use the adopted vc.Lingua revision. Wire is the default profile for Lingua messages between agents. Human renders structured Lingua content for review. Use the [Lingua state mapping](lingua-state-mapping.md) for approved Task and Attempt facts. Projects using plain messages apply the same routing and authority rules. Keep existing committed messages and receipts in their original representation.
