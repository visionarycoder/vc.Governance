---
title: Agent Identity and Persistence
address: governance/infrastructure/agent-identity-and-persistence
type: governance
owner: agent/ceo
status: active
aliases: [agent-identity-and-persistence]
tags: [agent-identity-and-persistence, governance]
version: 1.5.0
last_updated: 2026-12-04
---

# Agent Identity and Persistence

Every non-CEO agent is a **virtual actor**. The suite keeps its identity, ownership, obligations and mailbox available by [address](global-addressing.md) even when no model session is running. Authorized humans act through the single logical CEO authority as defined in [multi-human coordination](durable-context-and-rehydration.md#multi-human-coordination). The suite can run fewer workers than it has registered agents.

## Identity and authority

| Identifier | Lifetime and use |
| --- | --- |
| Suite and canonical agent address | Stable owner, recipient and contributor across work items, harnesses, restarts and model changes. |
| Assignment | PM-authorized work, scope, inputs, dependencies and reviewers. Can span activations. |
| Activation ID | One exclusive binding of the address to a harness and runtime. Issue a fresh ID on each wake or replacement. |
| Execution ID | One dispatch of an assignment within an activation. Renew on redispatch. |
| Message ID and correlation ID | One durable request or response and its conversation. Keep the same message ID on retry. |

Keep the role, authority reference and address history in the suite's approved portable registration records and lifecycle in its authoritative runtime. Use the [agent runtime directory](durable-context-and-rehydration.md#agent-runtime-directory). Keep the current binding and its revocation history in trusted harness records. A session, machine, model or work item cannot identify the owner. Recheck [ownership](../authority/ownership.md), holds, current PM generation, execution scope and contributor lineage at each delivery effect, including queued effects. Independent oversight uses the standing CEO mandate.

## Lifecycle

| State | Required behavior |
| --- | --- |
| Registered | Establish a unique address, role, authority reference, mailbox and durable context before accepting work. Enter Sleeping when ready. |
| Sleeping | Retain the identity and obligations with no live execution. Watch for eligible work outside the session. |
| Activating | Claim the address exclusively across all harnesses. Coalesce concurrent wake requests. Rehydrate and recheck authority before permitting effects. |
| Active | Process authorized requests serially for this address. Independent addresses may run concurrently within capacity. |
| Idle | The runtime is still bound and monitored. Reuse it for ready work. Otherwise put the agent to sleep at the next safe boundary. |
| Recovering | Freeze the affected execution, reconcile uncertain outcomes and follow [bounded recovery](agent-recovery.md) before another activation. |
| Retired | Refuse new delivery and activation. Preserve evidence and address history permanently. |

**Blocked** describes work. Record the dependency, responsible party, wake condition and finite next check. A blocked assignment can remain with a sleeping actor while another assignment at the same address becomes eligible. A blocked item never grants permission to resume itself.

## Scheduling and deactivation

The PM decides which delivery work is eligible and sequences it against PO priorities. The suite harness places eligible work within recorded capacity, using PM order and a stable tie-breaker. Record each wait and its deadline. Recheck readiness on assignment, [message arrival](../messaging/active-message-queue.md), dependency release, due timer, capacity release and startup. An activation grants no new work or decision rights.

To deactivate, stop taking turns, finish or reconcile effects, persist the [checkpoint and log tail](durable-context-and-rehydration.md), pending obligations and next checks. Revoke the activation and all its executions before releasing the slot. Confirm Sleeping only after durable handoff and a queue recheck coordinated with enqueue. If work arrived, continue under a valid binding or leave a durable wake request. A crash, missing heartbeat or uncertain handoff requires recovery.

Before retirement, revoke access and reconcile assignments, messages, timers and ownership under the recorded transfer decision. Hold unresolved items for the CEO. Never recycle the address.

## Continuity

Keep dispatch, durable queue observation, timer checks, PM and auditor health monitoring, independent audit coverage and supervisor recovery available without continuous model sessions. Preserve their separate authorities and alert routes. The CEO watches for loss of the harness itself. No delivery worker can replace these duties.

After host restart, restore the full logical roster, reconcile pending effects and invalidate old bindings. Verify exclusive PM authority and independent coverage before delivery. Automatically resume previously running work after a planned restart only when the recorded plan permits it, inputs are unchanged and no hold applies. Keep sleeping agents available on demand. Preserve pauses and stops. A requirements change requires explicit CEO resume. Rebuilding agents continues the same increment.
