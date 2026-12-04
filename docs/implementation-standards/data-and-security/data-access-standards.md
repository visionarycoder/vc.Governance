---
title: Data Access Standards
address: standard/implementation/data-access
type: implementation-standard
owner: agent/sa
status: active
tags: [data-access-standards, implementation, standards]
aliases: [data-access-standards]
version: 1.1.0
last_updated: 2026-12-03
---

# Data Access Standards

## Persistent changes across releases

The owning Access AA records schema ownership, source and target versions, compatible readers and writers, ordering, backfill checkpoints, reconciliation rules and retirement criteria. The PO decides retention and business invariants. The Security Architect reviews data handling. Record the approved migration and restoration plan before dependent work. Use the [integration plan](../../software-delivery-governance/workflows/project-delivery.md#plan-and-prove-integration) for affected applications.

DevOps rehearses on approved representative data. Independent Test Developers verify counts, totals or other approved invariants before and after migration, interruption and restart, mixed-version access and restoration. Preserve observed versions, discrepancies, backup identifiers and recovery results. Stop promotion on unexplained differences. Retire the old representation only after dependent consumers have migrated and the recovery window permits removal.

## Rules

- Access components own persistence and external data-query behavior.
- Keep persistence models inside the owning boundary.
- Parameterize database commands.
- Use transactions only across the smallest required consistency boundary.
- Avoid hidden query execution and unbounded result materialization.
- Use asynchronous data APIs when available and appropriate.
- Define timeout, retry, and cancellation behavior.
- Do not expose provider-specific types through component contracts unless explicitly approved.
- Make schema and compatibility changes through governed Change Sets.
- Test queries against realistic data volume when performance matters.
