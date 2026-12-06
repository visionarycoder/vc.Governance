---
title: Status Records
address: governance/artifacts/status-records
type: governance
owner: agent/ceo
status: active
aliases: [status-records]
tags: [governance, status, scribe]
version: 1.3.0
last_updated: 2026-12-04
---

# Status Records

## Select the authoritative store

For new suites use suite-local SQLite by default for status, [Surface Area and corrective work](surface-area.md#corrections-and-publication). Agents query committed revisions. The Scribe publishes asynchronous Markdown views including `status.md`, `surface.md` and `fixes.md`. The EA records any alternative in the suite's [technology decision](../../the-method/templates/decision-records/technology-decision.md) following initial CEO direction. For each affected record type, specify one authoritative store and whether the suite requires a human-readable, grep-friendly text view. A status decision applies only to its stated scope. Existing suites retain their authoritative sources until migration. Apply the [shared events and local state contract](../infrastructure/durable-context-and-rehydration.md#shared-events-and-local-state): local SQLite remains the live transactional source for the selected record types, with portable accepted transitions and snapshots for recovery. Never merge binary databases through Git. The Scribe and runtime preserve pending publication and verify the published revision before declaring a portable checkpoint complete.

The suite hosts its agents and controls the records, permissions and recovery arrangements, including when a service hosts the data. The SA describes integration in System Design. The AA maps fields, identities, revisions and write behavior in Detailed Design. The PM controls work transitions and assignments. The [Scribe](../roles/scribe.md) is the sole agent writer for every status store and every suite Markdown file. Independent audit and supervisor event logs are separate from status records. Reconcile their status projections through the Scribe after recovery.

## Resolve and update

Give each record a stable logical address, ID, state, assignee, updated time, notes and revision. Use the applicable workflow's states. Link to the owning work item and decision evidence. Use the address and observed revision in assignments, requests and reviews. The suite resolves the address to exactly one target. If resolution is missing or ambiguous, pause the affected update and notify the PM.

| Store | Example resolution for `status/manager/M1` | Write condition |
| --- | --- | --- |
| Markdown | Row M1 in `docs/plan/status.md` | Compare the expected file revision and atomically replace the file, preserving unrelated rows. |
| Azure DevOps | A work item ID in the suite's project | Apply the field update only if the expected work item revision still matches. |
| SQLite | A row keyed by the stable address | Update the matching row and advance its revision in one transaction. A zero-row update requires reconciliation. |

The Scribe resolves the target, checks authorization and applies the expected revision condition as part of the write. A creation requires expected absence. Preserve the request ID across retries and return the original receipt for an identical completed request. Reject reuse of the ID with a different payload. Reconcile uncertain outcomes before replay. A stale revision returns to the owner with the current revision. Record the new revision and source address in the receipt.

When switching stores, pause writes, reconcile pending requests, and verify the migrated records and historical revision references. Switch the resolver once, retire the old write route, and resume under the new mapping. Preserve the logical address and invalidate outstanding requests against the old mapping.

## Publish a text view

In SQLite commit the record, receipt and pending publication in one transaction. Track source and published revisions separately. Resume pending publications after restart and prevent older exports from replacing newer views. When Markdown is authoritative, use the source directly. For a required export, the Scribe regenerates a read-only view from confirmed source revisions. Use one line per record, stable field names, deterministic ordering by address, and escaped embedded line breaks. Include the source address, ID and revision so readers can check freshness. Route edits to the authoritative record. If export fails, mark the view stale, notify the PM and retry the export from the source without replaying the successful status change.
