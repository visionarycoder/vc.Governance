---
title: Global Addressing
address: governance/infrastructure/global-addressing
type: governance
owner: agent/ceo
status: active
aliases: [global-addressing]
tags: [global-addressing, governance]
version: 1.1.0
last_updated: 2026-12-04
---

# Global Addressing

Everything receives a globally unique, human-readable slug address. Examples: `agent/sa`, `requirement/customer/create`, `contract/customer`, `work/customer/create-017`. An address is identity, not a filesystem path.

The globally unique agent key combines a stable suite ID with a canonical address. Within that suite use the existing short form, such as `agent/pm`, `agent/aa/manager/orders`, `agent/dev/access/customer` or `agent/test-dev/engine/pricing`. Carry the suite ID explicitly at harness boundaries. Role and assigned scope distinguish agents. Keep host, model, session, execution and increment out of the key.
