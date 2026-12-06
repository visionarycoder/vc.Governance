---
title: Surface Area
address: governance/artifacts/surface-area
type: governance
owner: agent/ceo
status: active
aliases: [surface-area]
tags: [governance, surface-area]
version: 1.1.2
last_updated: 2026-12-05
---

# Surface Area

The Surface Area exposes addressable discoverability entries such as `surface/customer/create`. Agents load only relevant entries and follow references to contracts or detailed designs as needed.

## Reuse review

For each capability capture its stable address, owning component, responsibility, ontology terms, visibility, contract, inputs and outputs, dependencies, source symbol, revision and work item. Distinguish planned, in-progress, available, deprecated and retired capabilities. Link reuse candidates and replacements. Include internal handlers and helpers for discovery while preserving access boundaries. Track [contract publication](../../implementation-standards/architecture/contracts-and-public-surface.md#contract-publication-before-service-implementation) and service readiness independently. A published contract can satisfy a development dependency while the service remains in progress. Keep runtime availability and integration acceptance pending until independently verified.

The owning AA keeps entries current through the Scribe as work is planned, accepted, moved or removed. Check actual source and dependencies against the recorded revisions. Reconcile stale or missing entries before relying on them. Use the [increment and implementation reviews](../workflows/implementation.md) on startup and revisit changed entries when work resumes.

Link each published contract entry to the immutable publication proof for its exact artifact revision and digest. Resolve that proof and the producer work revision in the authoritative store before relying on a contract prerequisite.

## Corrections and publication

Use the authoritative corrective work store (published as `fixes.md` by default) for corrective work after initial development, including code cleanup, refactoring, defects, CEO-directed edits and technical debt. Link the original evidence, impacted revisions, architect's disposition, [priority](../workflows/clone-detection.md#technical-debt-priorities), PM ticket, owner and verification or exception. Keep dismissed matches in the scan evidence. Do not turn every analyzer match into a ticket. A change to approved behavior follows the [requirement change workflow](../workflows/requirement-change.md).

Use the [status record and publication rules](status-records.md). The Scribe publishes `surface.md` and `fixes.md` asynchronously as durable, grep-friendly views of the suite-local SQLite records by default. Publication lag cannot block a current database read or justify using a stale view.
