---
title: Active Message Queue
address: governance/messaging/active-message-queue
type: governance
owner: agent/pm
status: active
aliases: [active-message-queue]
tags: [active-message-queue, governance]
version: 1.2.0
last_updated: 2026-12-04
---

# Active Message Queue

The active queue contains only messages that need attention. Resolved messages leave active context but remain durable and historically discoverable. Resolved does not mean deleted.

Persist each accepted message and its pending delivery together before acknowledging receipt. Keep the mailbox available outside the recipient runtime. Coordinate enqueue, activation and deactivation so every eligible message has a current consumer or a durable wake request. Coalesce wakes without dropping distinct messages.

Scan pending deliveries on startup and at finite intervals even if a notification is lost. Track readiness, due time, attempts and next check outside the worker. Preserve the original deadline during capacity waits and restarts. Escalate missed activation deadlines to the PM under [worker recovery](../infrastructure/agent-recovery.md#worker-recovery). Held work stays queued until authorized.

For [coordinated runtimes](../infrastructure/durable-context-and-rehydration.md#multi-human-coordination), the authoritative queue is local to the single runtime host. Remote clients use authenticated enqueue and receipt operations; Git is never a live queue. Across per-agent context and queue databases, commit the processed message ID, local mutation and pending outgoing effects atomically at the mutation owner. Acknowledge or retry the runtime message using the durable receipt; reconcile uncertain effects and conflicting ID reuse. Do not acknowledge successful processing solely from a model response or assume an atomic cross-file transaction.
