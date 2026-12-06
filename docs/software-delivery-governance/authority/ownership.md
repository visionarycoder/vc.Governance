---
title: Ownership
address: governance/authority/ownership
type: governance
owner: agent/ceo
status: active
aliases: [ownership]
tags: [governance, ownership]
version: 1.4.2
last_updated: 2026-12-05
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

## Resolving instructions

Apply the suite’s adopted Governance revision. The registry resolves who holds each grant. The work lifecycle and its matching transition table govern state changes. The assignment narrows permitted operations. Skills, templates, examples and local tool output cannot add authority, waive evidence or broaden scope. If applicable rules disagree, suspend the affected operation, preserve both references and use [authority and escalation](authority-and-escalation.md). Do not select the least restrictive interpretation.

| Artifact or action | Design or decision | Execution |
| --- | --- | --- |
| Application code and specialist deliverables | Assigned AA approves the plan after SA conformance review of Detailed Design | Assigned Developer |
| Shared environment resources, including runners | Infrastructure AA | Infrastructure Developer |
| Deployment, migration execution and pipeline automation | DevOps Architect | DevOps Developer under the release authorization |
| Verification design, test suitability and evidence | TA after SA verification design review | Independent Test Developer implements tests, fixtures and test harnesses |
| Product behavior, user journeys and user acceptance | PO after product handoff | PO decides from user feedback and independent evidence |
| Suite Markdown, status, registry and Surface Area writes | Registered owner or CEO-authorized delegate approves content. PM controls work transitions. | Scribe commits authorized requests |

Separate resource provisioning from test fixture setup and deployment even when all three run in the same pipeline. Use the [work procedure](../work/agent-work-procedure.md) for plan approval, independent review and recovery.

## Specialist assignments

During discovery and whenever scope changes, the SA identifies each managed schema, environment and interactive client in System Design. The PM reconciles these with CEO grants and records each applicable pair below under existing [AA](../roles/application-architect.md) and [Developer](../roles/developer.md) roles. Record the reason for each excluded category. Use the exact approved resource ID as the component ID in distinct AA and Developer addresses. A managed schema uses its schema resource ID even when its Access component has a different ID. Bind design, implementation and execution artifacts separately. For each grant the Scribe records the grant revision, scope, agent address, assignee, reviewers and handoff evidence before dispatch.

| Trigger | Design owner | Implementation and handoff |
| --- | --- | --- |
| Suite manages a persistent schema | Database Architect (Database AA) owns the physical model, keys, constraints, indexes, compatibility window, migration sequence and recovery design. | Database Developer implements versioned definitions, migration scripts, resumable backfills and recovery scripts. Supply the reviewed artifact digest and reconciliation instructions to DevOps. |
| Suite manages an environment | Infrastructure AA owns environment selection, topology, capacity, isolation, configuration baseline, provisioning, drift correction, reset and retirement. | Infrastructure Developer implements infrastructure as code, provisions approved targets, records actual revisions and drift, and executes authorized retirement with cleanup evidence. Supply the accepted target revision to DevOps. |
| Application has an interactive client | Client AA owns the client Detailed Design for each platform, including navigation, presentation, state lifetime, accessibility and Manager contracts consumed. | Client Developer implements the presentation and Manager calls. Supply the client build, Manager version and journey mapping for independent verification. |

For a simple schema the CEO can grant the same assignee both the Access AA and Database Architect assignments. Register each grant at its own [component-scoped address](../infrastructure/global-addressing.md), such as `agent/aa/access/orders` for Access design and `agent/aa/database/orders-schema` for physical schema design. Route each assignment and authorize its effects under the matching grant. Keep the artifact ownership and decision records distinct. Access owns resource behavior and mapping. A schema shared across components has one Database Architect. The SA resolves cross-component compatibility and ordering. Database ownership never grants another component direct resource access.

Apply the ordinary SA design review, AA plan approval and independent verification to each pair. Apply the independent acceptance rules across all grants held by an assignee. A contributor cannot approve their own implementation or verification under either address. Split work spanning scopes into linked assignments. Recheck the current registry and accepted input revisions before consuming a handoff. On drift, hold affected work and revalidate dependent evidence. Route design disputes to the SA and ownership disputes to the CEO.
