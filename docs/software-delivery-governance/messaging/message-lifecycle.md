---
title: Message Lifecycle
address: governance/messaging/message-lifecycle
type: governance
owner: agent/pm
status: active
aliases: [message-lifecycle]
tags: [governance, message-lifecycle]
version: 1.1.0
last_updated: 2026-12-04
---

# Message Lifecycle

A message contains address, From, To, Regarding, referenced artifacts, state, and content. A message may result in direct clarification, escalation, a durable decision, or a work request to the PM.

Record the suite ID, stable message address as ID, canonical sender and recipient, correlation ID, related assignment when applicable, and receipt time. Link replies to the original request. Authenticate the sender independently of message content.

Distinguish durable acceptance, delivery, processing and final disposition. Retry an interrupted delivery using the same ID. Deduplicate by suite, canonical recipient and message ID. Return the recorded disposition for an identical retry and reject conflicting content under that ID. Reconcile uncertain effects by action ID before retrying. Record rejection or escalation for undeliverable requests. A receipt alone never completes work.
