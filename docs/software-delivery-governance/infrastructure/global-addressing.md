---
title: Global Addressing
address: governance/infrastructure/global-addressing
type: governance
owner: agent/ceo
status: active
aliases: [global-addressing]
tags: [global-addressing, governance]
version: 1.1.2
last_updated: 2026-12-05
---

# Global Addressing

Everything receives a globally unique, human-readable slug address. Examples: `agent/sa`, `requirement/customer/create`, `contract/customer`, `work/customer/create-017`. An address is identity, not a filesystem path.

The globally unique agent key combines a stable suite ID with a canonical address. Within that suite use the existing short form, such as `agent/pm`, `agent/aa/manager/orders`, `agent/dev/access/customer` or `agent/test-dev/engine/pricing`. Carry the suite ID explicitly at harness boundaries. Role and assigned scope distinguish agents. Keep host, model, session, execution and increment out of the key.

Register each Application Architect at a complete address formed by appending its registered component ID to the AA namespace. A component ID may contain multiple slug segments, as in the component ID `manager/orders` and address `agent/aa/manager/orders`. Resolve the full address and exact component grant before routing. Reject a bare role, a wildcard, a partial component path, or a component mismatch.

For a [specialist AA assignment](../authority/ownership.md#specialist-assignments), use the approved resource ID as the component ID. When one assignee holds multiple grants, bind each assignment to the address for its resource. Resolve suite-wide roles such as `agent/sa` and `agent/ea` at their registered suite addresses.
