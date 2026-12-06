---
title: Agent Recovery
address: governance/infrastructure/agent-recovery
type: governance
owner: agent/ceo
status: active
aliases: [agent-recovery]
tags: [agent-recovery, governance]
version: 1.5.1
last_updated: 2026-12-04
---

# Agent Recovery

Recovery levels are Continue, Resume, Rehydrate, Rebuild, and Rebirth. Every level retains the same agent address. Rebirth destroys untrusted session history and reconstructs the agent from authoritative state. Durable state, checkpoints, and the rehydration flow are defined in [durable context and rehydration](durable-context-and-rehydration.md).

Before replacing a writer, apply the [pause and recovery procedure](../work/agent-work-procedure.md#pause-recover-and-reassign) and reconcile outstanding effects.

## Recovery policy

Adopt [recovery-policy.json](../../../templates/agent-context/recovery-policy.json) as the suite default. The DevOps Architect proposes any override to the CEO. Record the authorized complete policy, scope, reason, revision and digest before activation. The PM, auditor and supervisor use the same effective revision. Requalify changed policy before normal work. Never extend a running incident's deadline or reset its attempt count by changing policy.

| Signal | Default | Observer and response |
| --- | --- | --- |
| Worker heartbeat | Every 60 seconds | PM records loss after 3 consecutive misses (180 seconds). |
| Worker nudges | At 180 and 300 seconds | PM sends each at most once per lapse. |
| Worker recovery | At 600 seconds | PM starts bounded recovery, up to 3 attempts per incident. |
| PM heartbeat | Every 30 seconds | Auditor requests supervisor recovery at 120 seconds of silence or overdue actionable progress. |
| Auditor heartbeat | Every 30 seconds | Supervisor alerts the CEO and initiates recovery after 3 misses (90 seconds). |
| Supervisor recovery | Up to 3 attempts | Per incident for a PM or auditor. Stop and alert the CEO at exhaustion. |

Use exactly the template keys once each. Require schema version 1 and positive integer values. Reject missing, duplicate, unknown or invalid settings before dispatch. Require `workerHeartbeatSeconds * missedHeartbeatThreshold <= firstNudgeSeconds < secondNudgeSeconds < workerRecoverySeconds` and `pmHeartbeatSeconds < pmRecoverySeconds`. The missed heartbeat threshold applies to workers and the auditor. The PM has its own explicit deadline. These clocks do not change technology decision deadlines.

### Sleep and activation

For delivery workers distinguish a [confirmed sleep](agent-identity-and-persistence.md#scheduling-and-deactivation) from a stalled activation. During sleep no heartbeat is due. A quiet mailbox needs no model call. On eligible work request one activation and track a finite activation deadline from first eligibility, including capacity waits. If activation fails or misses its deadline, notify the PM immediately and open a bounded worker incident. Do not nudge a nonexistent runtime. A normal wake consumes no recovery attempt. Never use sleep to erase an open incident or overdue obligation.

PM and auditor heartbeat and progress deadlines apply continuously to the responsible services, even between model calls. The supervisor independently checks coverage. Record binding changes and deadlines outside agent sessions.

### Timing and escalation

- Measure elapsed time with an independent monotonic clock. Start heartbeat timing at activation or the last observed heartbeat. Measure overdue progress from the recorded due time of an outstanding action. An idle queue has no overdue action. A heartbeat never proves progress. For worker and PM decisions use the longer lapse. Record loss of heartbeat separately even when a first nudge is scheduled later.
- A registered long operation has an owner, independent progress signal and finite next check. Defer its progress deadline until that check while continuing to require heartbeat. Suspend both worker clocks only for an authorized zero-cost dependency pause with a recorded next check and no other runnable obligations. The PM checks the dependency. On clearance reconcile outstanding actions, resolve Blocked through Defined, and reassign under a fresh execution before waking the worker. Start its clocks at activation. An expired wait must be reconciled or escalated.
- Act at or beyond each threshold. Timers are absolute from the relevant baseline. A delayed poll applies only the highest due action. Deduplicate by incident and action. Preserve elapsed time and deadlines across restart from trusted timestamps. If time or state is uncertain, pause for reconciliation.
- Continue by prompting. At the recovery deadline choose Resume for intact context under fresh execution authority, Rehydrate for missing session context, Rebuild for invalid checkpoints or logs, or Rebirth for untrusted sessions. Select the least disruptive safe level. Revoke stale authority before replacement. Count each recovery attempt durably before dispatch. Prompts and duplicate requests do not count. Allow only one pending attempt. Reconcile uncertain effects before retry.
- Preserve the count across replacement runtimes. Close the incident only after independently observed health and progress or a confirmed legitimate wait. After the final failed attempt stop automated recovery. Escalate worker incidents to their responsible authority and unresolved ownership to the CEO. Supervisor exhaustion goes directly to the CEO. Never reset a count by restarting a session.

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
