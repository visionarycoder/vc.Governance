---
title: Role-Combination Waivers
address: governance/authority/role-combination-waivers
type: governance
owner: agent/ceo
status: active
aliases: [role-combination-waivers]
tags: [governance, waivers, authority, separation-of-duties]
version: 1.0.0
last_updated: 2026-12-12
---

# Role-Combination Waivers

Governance normally requires separation of duties: discovery and ontology are separate work items, and qualification approval and audit approval are separate decisions. A **role-combination waiver** is the one bounded exception. It is a recorded governance artifact — never prose — that lets the CEO authorize combined roles for one suite and gate.

## When a waiver is valid

A role-combination waiver is valid only when all of the following hold:

- The **CEO** grants it. No other role may grant, extend, or self-approve a waiver.
- It names a **suite** and a **gate**, or `all` gates for that suite. A waiver never applies outside its stated scope.
- It carries a **decision reference**: the `address@revision` of the durable CEO decision that authorizes the combination.
- It is **unexpired** and **not revoked**. Expiry and revocation are recorded in the waiver itself.
- The need is real: a single-operator or bounded suite where the independent [Scribe](../roles/scribe.md), auditor, supervisor, and qualification receipts cannot be produced independently.

## Who may grant one

Only the CEO. The CEO records the grant as a durable decision and references it from the waiver. This mirrors the rule that [ownership](ownership.md) authority cannot be delegated by an agent and that a temporary role cannot self-approve or bypass existing authority.

## Recorded artifacts, not prose

A waiver lives in a `waiver.json` record shaped like the [project delivery waiver template](../../../templates/project-delivery/waiver.json). Prose in a status file waives nothing. The [Governance Auditor](../roles/governance-auditor.md) compares each waiver with its governing decision, and the validator enforces the record.

| Field | Meaning |
| --- | --- |
| `schemaVersion` | Waiver record schema version; currently `1`. |
| `suite` | The suite the waiver applies to. Must match the delivery scope. |
| `gate` | `ready`, `design`, `planned`, `integrated`, `closed`, or `all`. Must match the gate under validation. |
| `grantedBy` | Must be `ceo`. Any other value fails validation. |
| `decision` | `address@revision` of the durable CEO decision authorizing the combination. |
| `combinedRoles` | The roles the CEO combined; at least one. |
| `reason` | Why the combination is needed. |
| `expires` | Optional ISO date. The waiver fails once the date has passed. |
| `revoked` | Optional flag. A revoked waiver fails validation. |

## What a waiver relaxes — and what it never relaxes

When a valid, in-scope, unexpired, unrevoked waiver is supplied to the validator with `--delivery ... --waiver <waiver.json>`, it relaxes **exactly** the two enumerated separation-of-duties checks:

- discovery and ontology must not share a work item, and
- qualification approval and audit approval must not share a decision.

Everything else still fails closed: startup receipt presence, blocking holds, scope integrity, ontology baselines, reviews, plans, integration evidence, and acceptance. A waiver for a different suite or gate, a waiver not granted by the CEO, an expired or revoked waiver, and a malformed record all fail validation. The default path with no waiver is unchanged, and separation of duties is never removed for multi-operator suites.

```mermaid
flowchart TD
    A[CEO durable decision] --> B[Record waiver.json]
    B --> C{Supplied to validator?}
    C -- no --> D[Separation checks enforced]
    C -- yes --> E{Valid, in scope, unexpired, unrevoked?}
    E -- no --> F[Fail closed]
    E -- yes --> G[Relax the two enumerated separation checks]
    G --> H[All other delivery checks still enforced]
```

## Relationship to authority

A waiver narrows one enforcement for one suite and gate. It does not transfer ownership, create authority, or broaden scope. [Authority and escalation](authority-and-escalation.md) and [governance validation](../validation/governance-validation.md) continue to apply in full.