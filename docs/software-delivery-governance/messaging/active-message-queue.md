---
title: Active Message Queue
address: governance/messaging/active-message-queue
type: governance
owner: agent/pm
status: active
aliases: [active-message-queue]
tags: [active-message-queue, governance]
version: 1.1.0
last_updated: 2026-12-04
---

# Active Message Queue

The active queue contains only messages that need attention. Resolved messages leave active context but remain durable and historically discoverable. Resolved does not mean deleted.

Persist each accepted message and its pending delivery together before acknowledging receipt. Keep the mailbox available outside the recipient runtime. Coordinate enqueue, activation and deactivation so every eligible message has a current consumer or a durable wake request. Coalesce wakes without dropping distinct messages.

Scan pending deliveries on startup and at finite intervals even if a notification is lost. Track readiness, due time, attempts and next check outside the worker. Preserve the original deadline during capacity waits and restarts. Escalate missed activation deadlines to the PM under [worker recovery](../infrastructure/agent-recovery.md#worker-recovery). Held work stays queued until authorized.
