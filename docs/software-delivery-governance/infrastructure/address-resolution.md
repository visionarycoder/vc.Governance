---
title: Address Resolution
address: governance/infrastructure/address-resolution
type: governance
owner: agent/ceo
status: active
aliases: [address-resolution]
tags: [address-resolution, governance]
version: 1.2.0
last_updated: 2026-12-04
---

# Address Resolution

Addresses resolve logical identity to physical storage. Resolution must be deterministic. Moving storage must not change stable identity.

Resolve the trusted suite scope and [aliases](aliases-and-renames.md) first. Require one registered identity and route to its durable mailbox even while [sleeping](agent-identity-and-persistence.md). Resolve a live binding only for dispatch. Reject unknown, ambiguous, retired or wrong-suite destinations before delivery. Preserve the failed request and notify the PM or independent continuity route as applicable. Never create an agent from an incoming address.

Use the [agent runtime directory](durable-context-and-rehydration.md#agent-runtime-directory). Resolve the trusted suite root once across worktrees; map canonical `agent/<slug>` addresses to registered manifests and local context without scanning for running sessions. Require lowercase portable path segments (ASCII letters, digits and internal hyphens); reject empty, dot, traversal, separator-encoded, Windows-reserved or ambiguous segments and symlink/reparse-point escapes. Resolve registered legacy aliases without changing historical identity; migrate incompatible paths through an approved mapping. Verify the resolved path remains under the configured root. A remote harness submits the logical address to the runtime; direct file access grants no authority.
