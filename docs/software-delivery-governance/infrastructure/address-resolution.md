---
title: Address Resolution
address: governance/infrastructure/address-resolution
type: governance
owner: agent/ceo
status: active
aliases: [address-resolution]
tags: [address-resolution, governance]
version: 1.1.0
last_updated: 2026-12-04
---

# Address Resolution

Addresses resolve logical identity to physical storage. Resolution must be deterministic. Moving storage must not change stable identity.

Resolve the trusted suite scope and [aliases](aliases-and-renames.md) first. Require one registered identity and route to its durable mailbox even while [sleeping](agent-identity-and-persistence.md). Resolve a live binding only for dispatch. Reject unknown, ambiguous, retired or wrong-suite destinations before delivery. Preserve the failed request and notify the PM or independent continuity route as applicable. Never create an agent from an incoming address.
