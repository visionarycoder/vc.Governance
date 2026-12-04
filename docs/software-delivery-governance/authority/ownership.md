---
title: Ownership
address: governance/authority/ownership
type: governance
owner: agent/ceo
status: active
aliases: [ownership]
tags: [governance, ownership]
version: 1.4.0
last_updated: 2026-12-04
---

# Ownership

Every authoritative artifact has exactly one designated owner. Ownership establishes authority, accountability, modification rights, and escalation destination.

Ownership lookup must be deterministic:
```text
owner(artifact-address) -> agent-address
```

Ownership cannot be delegated by an agent. The CEO may explicitly delegate authority through a durable decision. An owner may use subagents, but remains accountable and retains ownership authority.

For all suite Markdown and status records in any selected store, the owner or an actor with durable CEO authorization approves the content and the suite [Scribe](../roles/scribe.md) performs the write. Preserve both identities in the record of the change.

## Suite registry

The PM maintains one suite-owned registry at `governance/ownership-registry`. The Scribe serializes all registry changes regardless of storage. Register the registry itself under the PM using the CEO-authorized startup baseline. Maintenance records existing grants. It cannot create authority. The auditor compares changes with the governing decisions.

| Required field | Meaning |
| --- | --- |
| Artifact address | Canonical stable identity after alias resolution |
| Owner | Exactly one registered, non-retired agent address, including while sleeping |
| Authority reference | Governing role and scope or durable CEO decision |
| Revision and validity | Expected previous revision, effective start, expiry if temporary, superseded record |
| Audit evidence | Request, authorizer, Scribe receipt and change reason |

Before creation, assignment, modification, review, reassignment and closure, resolve aliases and require exactly one current matching owner for each address. Reserve a new address and owner together under an expected-absence check before granting artifact writes. The registry bootstrap uses the CEO decision directly. Bind the PM maintenance request and Scribe execution separately. The auditor and supervisor retain their own append-only evidence without waiting for a registry write per event. Pin the registry revision in the assignment and recheck the affected grants at use. A delegate is recorded separately and never becomes a second owner. Preserve history across renames. On a changed grant suspend stale permissions and reconcile pending work before reissue. Missing, expired or disputed ownership blocks only affected work and goes directly to the CEO. No default falls to the SA, PM or Scribe.

## CEO-defined ad hoc agents

The CEO may designate an existing owner or establish a temporary agent by durable decision. Record its unique address, purpose, bounded artifacts and actions, reporting and review authorities, independence constraints, activation and expiry or completion condition, and successor or handback procedure. The PM registers the grant through the Scribe before dispatch. Apply ordinary LSI, review and recovery rules. A temporary role cannot self-approve or bypass existing authority.

On expiry or revocation, stop assignments, invalidate outstanding access, reconcile in-flight changes and transfer each address by recorded CEO decision. Preserve evidence and history. Block unresolved transfers and return them to the CEO.
