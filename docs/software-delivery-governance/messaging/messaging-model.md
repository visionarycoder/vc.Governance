---
title: Messaging Model
address: governance/messaging/messaging-model
type: governance
owner: agent/pm
status: active
aliases: [messaging-model]
tags: [governance, messaging-model]
version: 1.4.1
last_updated: 2026-12-15
---

# Messaging Model

Delivery agents communicate through PM-managed messaging. Independent audit observations, supervisor recovery requests and CEO alerts travel over the separate [continuity route](../infrastructure/agent-recovery.md#pm-continuity) even when PM messaging fails. The PM owns oversight of agent communications, maintains recipient routing and the active queue, tracks outstanding requests and responses, and follows up on blocked or undeliverable messages. Each recipient retains authority over its decisions.

Messages exchange information, questions, clarifications, notifications, negotiation, challenges, escalations, and work requests. Messages cannot independently authorize new work or artifact modification. The PM tracks escalations through the [authority and escalation paths](../authority/authority-and-escalation.md).

Send to the [logical address](../infrastructure/address-resolution.md) through the [durable queue](active-message-queue.md). Apply the [message lifecycle](message-lifecycle.md) across runtime changes. Preserve the independent continuity route even when delivery agents are sleeping.

Agent-to-agent message content is represented in Lingua v1, the framework communication language defined by vc.Lingua. The Wire profile is the default transmission format for agent-to-agent messages. The Human profile is the readable rendering used when a person reviews a message. Lingua records message content; it does not grant authorization. Agents represent Task and Attempt states with the canonical tokens in the [Lingua state mapping](lingua-state-mapping.md).
