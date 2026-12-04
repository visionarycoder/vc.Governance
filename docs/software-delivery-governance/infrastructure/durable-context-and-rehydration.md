---
title: Durable Context and Rehydration
address: governance/infrastructure/durable-context-and-rehydration
type: governance
owner: agent/ceo
status: active
aliases: [durable-context-and-rehydration]
tags: [context-management, durable-context, governance, rehydration]
version: 1.5.0
last_updated: 2026-12-04
---

# Durable Context and Rehydration

An agent's durable context is stored under its address so that any replacement runtime can be rehydrated by address and resume the same role. This document defines the governing contract. The schema and flow in the reference section are non-normative; the runtime directory and shared-state rules are normative.

## Contract

1. **Authoritative state wins.** Approved artifacts, work items, queues, and decision records are the source of truth. Durable context and session history are hints and never override them.
2. **One logical log per address.** Every agent address has one ordered, append-only context stream, even when its storage consists of separate event files. Entries are never edited or deleted. Resolved or superseded entries remain discoverable. Proposed or rejected changes are retained separately; they never become accepted transitions by merging branches.
3. **Addressable.** Durable context is located by address through [address resolution](address-resolution.md). Agents never depend on storage paths. Entries reference other things by address only.
4. **Ownership of writes.** Only the owning agent appends to its log. The PM may additionally append `recovery` events for delivery workers only. The auditor and supervisor retain independent recovery records outside PM control. No other agent writes to it.
5. **Tamper evidence.** Each entry carries a hash of its predecessor. A broken chain is a governance incident and requires Rebuild. Alert the PM for delivery workers. For the PM or auditor alert the independent supervisor and CEO directly.
6. **Retained by the application suite.** The suite hosts per-agent context, checkpoints and operational state in its own runtime storage. The approved portable durable record set belongs to the consuming suite's repository; it excludes private operational data.
7. **Mechanism is implementation-defined within the runtime directory contract.** Use the default `.agentic` layout below, a single authoritative runtime, and one authoritative source per record type. The EA may approve an equivalent storage mapping that preserves these properties. The JSONL schema below remains a local context stream example, not a Git merge format.

## Agent runtime directory

Each consuming application suite has one logical `.agentic` namespace, separate from version-controlled `.agents` instructions. All worktrees of the suite resolve the same trusted runtime root; a checkout does not start or acquire authority. In coordinated operation the local root resides on the authorized runtime host, not on a shared network filesystem. Remote harnesses and human clients use authenticated runtime operations; they do not open its SQLite files directly. The suite configures the root outside worker control and verifies its suite ID before resolution.

```text
.agentic/
  shared/                         # tracked, approved portable records
    configuration.json            # non-secret configuration, suite ID, schema
    agents/
      pm/manifest.json            # stable identity and authority references
      sa/manifest.json
    events/                       # immutable accepted events, one file per ID
    proposals/                    # immutable pending/rejected proposals and dispositions
    checkpoints/                  # portable manifests and artifact digests
  local/                          # ignored in Git
    runtime.db                    # dispatch, leases, mailboxes, timers, receipts
    agents/
      pm/context.db               # or context.md when approved
      sa/context.db
      sa/context.md               # optional Scribe-generated view
    sessions/
    logs/
    staging/
```

Map the established short address `agent/sa` to `.agentic/shared/agents/sa/manifest.json` and the configured local root's `agents/sa/` directory. Require an authorized registration and non-retired grant, not merely a file. Resolve aliases before computing paths. The address and suite ID are independent of host, operating system, session, worktree, provider and temporary assignment. A runtime index may cache the mapping; it cannot create identities. The CEO identity remains the existing root authority, not a second autonomous agent.

Track only approved, portable shared records. Exclude the entire `.agentic/local/` tree, SQLite files and sidecars, temporary data, tokens, credentials, private conversations and machine-specific paths. Enforce the boundary through pre-acceptance validation, not solely a Git ignore rule. Never put secrets or raw model history into shared events or proposals. The Security Architect approves content classification and repository access. Store large artifacts in their existing authoritative location and refer to them by address, revision and digest; do not duplicate requirements, ontology, architecture or decisions under this directory.

## Shared events and local state

- Use immutable, uniquely named JSON records for portable accepted events and separately identified proposals/dispositions. Include schema version, suite ID, event ID, canonical agent or artifact address, authenticated author and authorizer references, event type, expected prior revision, accepted sequence and previous digest for accepted events, resulting revision, causal/correlation references, and payload or approved artifact references. Specify canonical serialization and hashing in the suite's approved design. Never use wall-clock timestamps as the acceptance order.
- The runtime serializes accepted transitions per logical stream, checks current authority, expected revisions, dependencies, holds and event IDs. A repeated identical ID returns its original receipt; conflicting ID reuse is rejected and preserved as an incident. A Git merge of unique files does not establish authorization, semantic consistency or sequence. On divergent heads or stale proposals preserve both inputs, block dependent work and route disposition to the owning authority through the PM; the CEO resolves reserved or ownership conflicts. Append a new authorized resolution rather than rewriting history. Do not use last-write-wins.
- Maintain a single authoritative store for each record type. Approved artifacts and their owner decisions stay authoritative. Portable accepted events and snapshots are the replayable history for shared agent knowledge and durable transitions; SQLite is the transactional local operational store and can materialize that history. A status store selected under [status records](../artifacts/status-records.md) remains authoritative for live operations. Export its committed transitions through a transactional outbox with expected revisions and immutable receipts. Do not independently edit the export or import an old projection over a newer authoritative record.
- Commit state change, processed message ID and pending outbound effects together in the store that owns the mutation. Across runtime and per-agent databases reconcile by durable request IDs, receipts and idempotent outbox/inbox processing. Do not assume transactions spanning SQLite files are atomic. Reconcile uncertain external effects before retry. Local context can be SQLite, or an EA-approved single-writer Markdown context with a durable receipt protocol. If both exist, SQLite is the context source and Markdown is a Scribe projection. Do not synchronize in both directions.
- Distinguish a locally committed transition from a durably published shared record. Retain pending publications until verified against the protected repository revision. A portable checkpoint is complete only after every referenced durable record and artifact revision is accessible and its digests and sequence are verified. No release, work handoff or advertised portable recovery point may rely on unpublished durable knowledge. Store sufficient approved snapshots or events for reconstruction; do not treat a hash alone as a backup. Active mailboxes, leases, private context, uncommitted work and unexported effects are not recoverable from Git alone.
- Verify accepted chains and provenance on import, detect gaps, forks, stale bases and unauthorized additions, and replay in accepted causal order. Rebuild local projections in isolation and compare materialized state before adoption. Imported records cannot restore a live lease or PM generation. A new host must reconcile pending work and external effects under [recovery](agent-recovery.md), confirm exclusive authority and independent observation, and revalidate affected LSI checkpoints before permitting writes. Do not silently discard divergent local state.

## Multi-human coordination

The CEO remains the single logical root authority; named humans participate through authenticated requests and recorded approvals under the existing [CEO mandate](../roles/ceo.md). Record the real human identity, grant, expected revision and decision receipt. Human clients do not independently dispatch or manage agents. PM sequencing, ownership, Scribe writes, independent TA acceptance, auditor and supervisor continuity remain unchanged.

| Mode | Authority and allowed work |
| --- | --- |
| Standalone | One local runtime, one suite identity; the same storage and authorization rules apply. |
| Coordinated (default for multiple humans) | One authorized runtime host, one active control plane; clients and qualified workers may use different hosts and harnesses. The host serializes authorized mutations and fences all stale activations and generations at every consequential effect. |
| Disconnected | Only previously delegated, bounded work against its pinned inputs, recorded as isolated candidate work or proposals. No new global assignments, owner grants, accepted shared transitions, releases or authority changes. Before integration reconcile the candidate and its contributor history under the current PM, owners and independent verification. |

Loss of coordination is not permission to launch a second authority. Stop consequential shared writes if exclusive authority, observation or state cannot be verified. A planned host handoff requires quiescence, durable reconciliation, confirmed revocation of the former host and a fresh fenced generation authorized by the CEO. Git is the portable exchange and history layer, not a live lock, mailbox or leader election mechanism.

## What must be durable

Identity and role, authority reference, governance version in force, active work, open messages, decisions made, artifact revisions authored or reviewed, durable knowledge, and recovery history. Retain suite identity, contributor lineage, assignments, pending effects and receipts, holds, dependencies, deadlines and the next safe action by address. Keep authoritative queue and timer records outside sessions. Resolve current authority from live suite records on every wake.

## Checkpoints

A checkpoint is a derived, disposable summary of state at a given event sequence. It accelerates recovery and is never authoritative. Agents must take a checkpoint:

- at every work-item state change, approval, rejection, and escalation;
- before sleep, a planned restart or shutdown and when the PM initiates recovery.

Further cadence (for example every N events, or after a successful recovery) is a tuning decision of the implementation. Retain more than one recent checkpoint so a corrupt one falls back to its predecessor rather than forcing a Rebuild.

## Rehydration by address

1. **Resolve** the trusted suite and canonical address to its store deterministically. Confirm current registration, one runtime authority and the approved storage mapping.
2. **Load P0** (identity and governance): read the manifest and the role definition at the recorded governance version. If governance has changed, load the new rules and note the delta.
3. **Verify** the hash chain from the latest checkpoint to the tail.
4. **Load P1** (current work): start from the latest valid checkpoint, replay later events, and fetch referenced artifacts at their current approved revisions.
5. **Reconcile** replayed state against authoritative artifacts and queues. Artifacts win. Append a `recovery` event recording any correction.
6. **Load P2 and P3 lazily** by address as needed, per [context management](context-management.md).
7. **Resume** under the same address after checking the new activation, fresh dispatch, current inputs, holds and pending effects. Record routine wakes in the harness binding history. For incident recovery append a `recovery` event with the level used and the new runtime, and notify the PM for delivery workers. For PM or auditor recovery use [PM continuity](agent-recovery.md#pm-continuity) before resuming.

Recovery levels map to this flow as defined in [agent recovery](agent-recovery.md): Resume uses the manifest and log tail, Rehydrate performs all steps, Rebuild ignores the log and uses authoritative state only, and Rebirth additionally discards session history as untrusted.

## Reference schema (non-normative)

```text
.agentic/local/
  agents/sa/
    manifest.json        # identity snapshot; a cache rebuilt from the log
    events.jsonl         # append-only event log
    checkpoints/
      000042.json        # derived snapshot at event seq 42
```

Event record, one JSON object per line:

```json
{
  "seq": 43,
  "ts": "2026-11-24T20:40:00Z",
  "address": "agent/sa",
  "type": "decision",
  "subject": "work/customer/create-017",
  "refs": ["contract/customer"],
  "payload": {},
  "prev": "sha256:...",
  "actor": "agent/sa",
  "runtime": "session-id"
}
```

Event types: `identity`, `work-assigned`, `work-state`, `message-received`, `message-resolved`, `decision`, `artifact-revision`, `knowledge`, `checkpoint`, `recovery`. Large content stays in artifacts and is referenced by address.

Manifest fields: `suite`, `address`, `role`, `authority_ref`, `governance_version`, `last_seq`, `last_checkpoint`, `active_work`, `open_messages`, `status`.

## Related

- [Agent context templates](../../../templates/agent-context/README.md)
- [Agent identity and persistence](agent-identity-and-persistence.md)
- [Agent recovery](agent-recovery.md)
- [Context management](context-management.md)
- [Address resolution](address-resolution.md)
- [Global addressing](global-addressing.md)
