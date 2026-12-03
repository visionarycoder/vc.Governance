---
title: Agent Recovery
address: governance/infrastructure/agent-recovery
type: governance
owner: agent/ceo
status: active
aliases: [agent-recovery]
tags: [agent-recovery, governance]
version: 1.3.0
last_updated: 2026-12-03
---

# Agent Recovery

Recovery levels are Continue, Resume, Rehydrate, Rebuild, and Rebirth. Every level retains the same agent address. Rebirth destroys untrusted session history and reconstructs the agent from authoritative state. Durable state, checkpoints, and the rehydration flow are defined in [durable context and rehydration](durable-context-and-rehydration.md).

Before replacing a writer, apply the [pause and recovery procedure](../work/agent-work-procedure.md#pause-recover-and-reassign) and reconcile outstanding effects.

## Worker recovery

The PM owns routine prompting, reminders, nudges, restart and recreation for delivery agents, including the Scribe. At dispatch record a progress signal, expected response time, recovery deadline, retry limit and next action. Respect explicit waits and planned long operations. A zero-cost pause needs a wake-up when its dependency clears. After a missed response, nudge the worker, then recover it at the deadline. Before replacing a worker revoke the old execution, reconcile side effects and restore the authoritative assignment. Apply Scribe write fencing before replacement. Record attempts and outcomes. At the limit pause affected work and escalate to the responsible authority. Never restart indefinitely.

## PM continuity

The suite hosts a supervisor outside both PM and auditor runtimes. The DevOps Architect owns the supervisor design, the DevOps Developer implements it, and the CEO authorizes recovery limits. Neither implementer can activate a new PM by personal discretion. The supervisor records recovery events independently of PM and Scribe availability. At startup the CEO authorizes its bounded recovery policy, the independent auditor, alert destination, heartbeat and progress deadlines, retry limit and recovery evidence store. Verify the supervisor can act without a PM ticket, PM queue or Scribe receipt. Only one PM may hold current dispatch and transition authority.

1. The Governance Auditor compares independent heartbeat and actual progress with due assignments, queue receipts, wake-ups and recovery deadlines. A healthy heartbeat with overdue actionable work can still indicate a stall. Exclude recorded waits with a valid next check. A missed worker recovery first goes to the PM for disposition. If the PM misses its own response deadline or fails to carry out the bounded recovery procedure, treat it as a PM stall.
2. The auditor records the incident, alerts the CEO directly and requests recovery from the supervisor. The supervisor checks the current PM generation and failure evidence. Deduplicate requests for that generation. The auditor never becomes PM.
3. Freeze new dispatch, writes, approvals, releases and transitions under the failed generation. Allow independent observation and read-only work to continue. Revoke the old PM's authority at every enforcement point, including queued commands. If revocation cannot be confirmed, remain paused and notify the CEO. Do not start a competing PM.
4. The supervisor starts one replacement at `agent/pm` with a new execution ID and exclusive generation. Restore assignments, owner mappings, priorities, timers, pending messages, review decisions, LSI baselines, audit holds and Scribe receipts from suite state. Reconcile actual changes and in-flight external effects before retrying. Never replay an uncertain deployment or close work from session history.
5. Before enabling dispatch the auditor verifies exclusive authority, restored evidence and a read-only progress check against the reconciled queue. The replacement PM reauthorizes reconciled assignments and notifies workers. Keep uncertain items blocked. Record recovery and direct CEO notification independently, then reconcile Scribe projections. At the retry limit or on inconsistent state, hold affected operations for CEO intervention.

The supervisor independently monitors the auditor and reports loss of coverage to the CEO. Only the supervisor under the standing CEO policy may replace the auditor. If both monitors fail, the suite must deny new consequential actions when their authority expires. Require independent reconciliation before reopening. The PM cannot attest to its own recovery.
