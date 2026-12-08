---
title: Architecture and VBD Boundaries
address: standard/implementation/architecture-vbd
type: implementation-standard
owner: agent/sa
status: active
tags: [architecture-and-vbd-boundaries, implementation, standards]
aliases: [architecture-and-vbd-boundaries]
version: 1.6.4
last_updated: 2026-12-08
---

# Architecture and VBD Boundaries

## Client acceptance

For interactive clients the PO owns journeys, user acceptance decisions, user-visible outcomes and accessibility criteria. The SA defines Manager boundaries. The Client AA specifies navigation, local state lifetime, validation feedback, loading, empty, cancellation, failure and retry behavior. The Client Developer implements this design and calls only Managers for business operations. Keep business decisions in the governed components. The TA derives observable acceptance scenarios including keyboard interaction and responsive or platform-specific behavior where applicable. Independent Test Developers verify against the real Manager and record the target device, client version and observed outcome.

## Component types

- **Client** – consumes the suite; highest expected rate of change.
- **Manager** – orchestrates workflows for a domain.
- **Engine** – focused business or computational behavior, name-coupled to its handler types.
- **Access** – owns query and storage volatility for a resource, including an authoritative in-memory store.
- **Contract** – defines the approved component boundaries.
- **IFX** – the suite-local software framework for domain-neutral technical capabilities and their technical APIs.
- **Util** – cross-cutting concern handlers, named `Suite.Util.<Capability>`; see util-components.

## IFX scope

Use IFX for reusable infrastructure and technical utilities such as telemetry, serialization, clock abstractions and transport. IFX may expose technical interfaces and generic envelopes whose behavior and semantics are independent of suite business domains. The component that sends or receives a business payload owns its side of the interaction. A provider owns the published payload for its operation or event.

Business rules, component service contracts, and domain-bearing types belong to the [owning component](contracts-and-public-surface.md#rules). IFX and Util must never define, host, re-export or depend on them. A business type passed through a domain-neutral API stays owned by its component. Evaluate a proposed IFX type by its responsibility, public API, invariants and dependencies. A bounded buffer can have capacity and ordering rules that apply to any element type. An interface that defines a business operation or a Manager-to-Engine interaction remains a component contract even when every input and output is generic. Use neutral names for technical types and test whether the same API and rules apply in an unrelated business domain. For example, `BoundedBuffer<T>` has technical capacity and ordering rules. `PricingPolicy<T>` expresses a business capability even when its type argument is generic. Record any authorized exception to the placement rule in the [CEO override decision](../../the-method/templates/decision-records/ceo-override-decision.md) and link it from the affected design.

A technical provider implements an interface for a capability such as time, telemetry, or transport. A supplying component owns its business operations and payloads. Identify these roles separately in the design. Use a null or fixed default only when the technical contract permits it and the caller can safely proceed without the provider's normal effects. Record the selected implementation, its owning capability and any state or resource ownership. Apply [Access ownership](../data-and-security/data-access-standards.md#rules) to authoritative stores.

## Call hierarchy (closed list)

The table lists direct calls. The approved message bus exception below is the only additional Manager path.

| Caller | May call |
|--------|----------|
| Client | Manager |
| Manager | Engine, Access |
| Engine | Access |
| Any component | Technical APIs of IFX and Util |

- No other direct calls are allowed. A Client must never call an Engine or Access component directly.
- Engines must not call other Engines.
- Manager to Manager is permitted only indirectly, through the approved message bus. The calling manager acts as a **virtual client** of the called manager and may consume only its public contract.
- A Client may communicate with a Manager through the same approved message bus.
- Generic types remain opaque unless they cross a governed boundary.

## Internal structure

Managers, Engines, and Access components follow the shared [component internal handler pattern](../../the-method/project-design/service-implementation-handlers.md). Each component keeps its handler implementation types in its own `Internal/Handlers/` directory. The pattern standardizes placement, DI creation, and dispatch while preserving component-specific responsibilities.

- Manager handlers coordinate Access and Engine calls. Their control flow uses `if/else` and loops; business rules and transformations belong in Engine handlers.
- Engine handlers perform small, stateless business-rule or transformation steps. Obtain approved stored parameters through Access contracts. Keep decision logic with the component responsible for the rule.
- Access handlers own [resource and storage details](../data-and-security/data-access-standards.md#rules). Generic Access operations route by an explicit `typeof(T)` switch and use DI to create the selected handler.
- Handlers remain implementation details; they do not expand contracts or bypass the component hierarchy.
- Component responses carry `Success`, `ErrorsCollection`, and `FaultsCollection`. `Success` is the operation outcome and is not inferred from collection emptiness.
- Dependency injection and lifecycle rules must preserve component boundaries.
- The IFX Application Architect owns the suite-local IFX design. The SA approves cross-component changes and identifies the affected components.

## Volatility ordering

The rate of change is highest in Clients and lowest in Access components: Client > Manager > Engine > Access. Boundaries exist to contain this volatility.

## Change rule

A Developer must not bypass a boundary to reuse convenient code. Escalate reuse or extraction needs to the owning Application Architect. Cross-component sharing requires an approved design and PM-orchestrated work.

For eligible technical matches follow [IFX reuse escalation](../../software-delivery-governance/workflows/ifx-reuse-escalation.md). Pause dependent implementation for approved shared work. The PM follows the reassignment procedure before waking a paused Developer.

## Stop conditions

Stop and message the owning Application Architect when:
- the work requires an unapproved dependency;
- a component must call through another component's internals;
- existing code cannot be reused without violating ownership;
- a design, work item or implementation would place a business contract, object or rule in IFX, Util or a global shared project;
- the implementation conflicts with the System Design or Detailed Design;
- the implementation conflicts with the code quality or coding standards.
