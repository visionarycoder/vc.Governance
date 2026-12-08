---
title: Data Access Standards
address: standard/implementation/data-access
type: implementation-standard
owner: agent/sa
status: active
tags: [data-access-standards, implementation, standards]
aliases: [data-access-standards]
version: 1.2.3
last_updated: 2026-12-08
---

# Data Access Standards

## Persistent changes across releases

The [Database Architect](../../software-delivery-governance/authority/ownership.md#specialist-assignments) records schema ownership, source and target versions, compatible readers and writers, ordering, backfill checkpoints, reconciliation rules and retirement criteria. The PO decides retention and business invariants. The Security Architect reviews data handling. Record the approved migration and restoration plan before dependent work. Use the [integration plan](../../software-delivery-governance/workflows/project-delivery.md#plan-and-prove-integration) for affected applications.

The Database Developer supplies versioned scripts and the Access AA confirms mapping compatibility. The DevOps Developer rehearses the approved migration on approved representative data. Independent Test Developers verify counts, totals or other approved invariants before and after migration, interruption and restart, mixed-version access and restoration. Preserve observed versions, discrepancies, backup identifiers and recovery results. Stop promotion on unexplained differences. Retire the old representation only after dependent consumers have migrated and the recovery window permits removal.

## Rules

- Assign each authoritative suite data store to an Access component, including in-memory stores that retain records across calls. Encapsulate its lifecycle and queries behind the owning Access contract. Keep call-local values and client presentation state with the component that owns their behavior. A replaceable performance cache has one named owner. Use the component that owns its use when its state boundary allows caching, or the technical Util that supplies the cache. Engine handlers remain stateless. Treat any cache used as the authoritative record source as a store.
- An Access component may own storage and retrieval of versioned decision parameters such as rates, limits and lookup tables. The responsible Engine applies the business rules and validates the business meaning of the parameters it consumes. If the design introduces executable expressions or a rules interpreter, identify its volatility and obtain the SA's design decision before implementation.
- Keep persistence models inside the owning boundary.
- Parameterize database commands.
- Use transactions only across the smallest required consistency boundary.
- Avoid hidden query execution and unbounded result materialization.
- Use asynchronous data APIs when available and appropriate.
- Define timeout, retry, and cancellation behavior.
- Keep EF expressions, provider types and deferred queries inside Access. Apply filtering, projection and bounds before materializing contract results. Transport approved filter data across boundaries without returning IQueryable or database contexts.
- Make schema and compatibility changes through governed Change Sets.
- Test queries against realistic data volume when performance matters.
