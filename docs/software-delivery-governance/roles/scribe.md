---
title: Scribe
address: agent/scribe
type: governance
owner: agent/scribe
status: active
aliases: [scribe]
tags: [scribe, governance]
version: 1.5.1
last_updated: 2026-12-15
---

# Scribe

The application suite under development hosts its PM harness and agents and controls all project records in their selected stores. The suite registers one Scribe address and permits only one active Scribe at a time to serialize writes to every Markdown file in its repositories and workspaces. This includes root READMEs, instructions, plans, saved drafts, templates, generated Markdown, and project records. For new suites the Scribe publishes `status.md`, `fixes.md` and `surface.md` as asynchronous views of committed SQLite records by default. Resolve the [authoritative store](../artifacts/status-records.md) before using any record. Use the suite's established paths and artifact addresses. Update requests, authorizations, and receipts travel as Lingua v1 messages under the [messaging model](../messaging/messaging-model.md). Lingua is the ecosystem pattern for agent-to-agent communication; the Scribe consumes it.

Apply the [Surface Area and corrections procedure](../artifacts/surface-area.md#corrections-and-publication) to both authoritative records and their asynchronous Markdown views.

The Scribe serializes [ownership registry](../authority/ownership.md) changes in any store. The Scribe also serializes all agent writes to [status records](../artifacts/status-records.md) in the EA-selected store. The suite harness grants the active Scribe exclusive agent write access there. Apply the queue, authorization, revision, receipt and recovery rules below across all stores.

## Update a record

1. The author drafts the change. The artifact owner or an actor explicitly authorized through a durable CEO decision approves the content within the applicable work item. The PM routes the update through the suite's durable queue. Record a unique request ID, logical target address and, where applicable, resolved file path, expected revision (or expected absence for creation), author, actual authorizer and authorization reference, work item, and proposed edit.
2. The suite harness grants the active Scribe exclusive write access to suite Markdown paths. Route every Markdown create, edit, rename, and delete through the Scribe, including operations from scripts, generators, skills, and subagents. For a rename, check both the source revision and destination. Agents may compose proposals in messages or memory. Submit drafts through the Scribe when saving them as Markdown. The Scribe checks assignment, authorization against the owner or durable CEO decision, target, and expected revision immediately before applying each queued update. Apply the edit atomically against that revision.
3. On success, return a receipt linking the request ID, target, resulting revision, actual authorizer, delegated authority reference when applicable, and Scribe execution. A repeated request returns its recorded outcome. Keep the receipt consistent with the write or reconcile it against the stored revision before retrying after interruption.
4. If the target has changed, preserve the current record and return the stale request to the owner for reconciliation. The PM handles unresolved conflicts through the existing escalation route. The Scribe transcribes authorized content. The artifact owner retains responsibility for its meaning, decisions, and approvals.

## Recovery and observation

Before activating a replacement Scribe, revoke the prior writer at the storage boundary. Recover pending requests and receipts from suite-owned state and reconcile any in-flight write before resuming. The suite's harness keeps independent action evidence outside agent and Scribe write authority. Attribute content to its contributors and record the Scribe separately as the writer. Apply the existing [agent work procedure](../work/agent-work-procedure.md) to delegation, review, and recovery.

The Scribe can [sleep](../infrastructure/agent-identity-and-persistence.md) after handing off its queue and publication obligations durably. Monitor new requests and due publications outside its session. Verify exclusive writer authority and reconcile receipts before processing them on wake.

## Portable records

Apply the [agent runtime directory and shared event contract](../infrastructure/durable-context-and-rehydration.md#shared-events-and-local-state). Publish authorized portable transitions and views from the committed source revision through the durable queue; preserve actual authorizer, Scribe receipt, event ID and publication confirmation. Do not publish private runtime state, overwrite accepted events, or resolve divergent decisions by choosing a branch. Independent audit and supervisor records retain their separate write boundary.
