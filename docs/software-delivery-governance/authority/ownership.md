---
title: Ownership
address: governance/authority/ownership
type: governance
owner: agent/ceo
status: active
aliases: [ownership]
tags: [governance, ownership]
version: 1.2.0
last_updated: 2026-12-03
---

# Ownership

Every authoritative artifact has exactly one designated owner. Ownership establishes authority, accountability, modification rights, and escalation destination.

Ownership lookup must be deterministic:
```text
owner(artifact-address) -> agent-address
```

Ownership cannot be delegated by an agent. The CEO may explicitly delegate authority through a durable decision. An owner may use subagents, but remains accountable and retains ownership authority.

For all suite Markdown and status records in any selected store, the owner or an actor with durable CEO authorization approves the content and the suite [Scribe](../roles/scribe.md) performs the write. Preserve both identities in the record of the change.
