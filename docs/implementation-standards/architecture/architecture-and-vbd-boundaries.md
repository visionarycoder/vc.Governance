---
title: Architecture and VBD Boundaries
address: standard/implementation/architecture-vbd
type: implementation-standard
owner: agent/sa
status: active
tags: [architecture-and-vbd-boundaries, implementation, standards]
aliases: [architecture-and-vbd-boundaries]
version: 1.6.1
last_updated: 2026-12-04
---

# Architecture and VBD Boundaries

## Client acceptance

For interactive clients the PO owns journeys, user acceptance decisions, user-visible outcomes and accessibility criteria. The SA defines Manager boundaries. The Client AA specifies navigation, local state lifetime, validation feedback, loading, empty, cancellation, failure and retry behavior. The Client Developer implements this design and calls only Managers for business operations. Keep business decisions in the governed components. The TA derives observable acceptance scenarios including keyboard interaction and responsive or platform-specific behavior where applicable. Independent Test Developers verify against the real Manager and record the target device, client version and observed outcome.

## Component types

- **Client** – consumes the suite; highest expected rate of change.
- **Manager** – orchestrates workflows for a domain.
- **Engine** – focused business or computational behavior, name-coupled to its handler types.
- **Access** – query and persistence patterns; lowest expected rate of change.
- **Contract** – defines the approved component boundaries.
- **IFX** – the suite-local software framework holding generalized, consolidated code so components avoid duplication.
- **Util** – cross-cutting concern handlers, named `Suite.Util.<Capability>`; see util-components.

## Call hierarchy (closed list)

The table lists direct calls. The approved message bus exception below is the only additional Manager path.

| Caller | May call |
|--------|----------|
| Client | Manager |
| Manager | Engine, Access |
| Engine | Access |
| Any component | IFX, any Util |

- No other direct calls are allowed. A Client must never call an Engine or Access component directly.
- Engines must not call other Engines.
- Manager to Manager is permitted only indirectly, through the approved message bus. The calling manager acts as a **virtual client** of the called manager and may consume only its public contract.
- A Client may communicate with a Manager through the same approved message bus.
- Generic types remain opaque unless they cross a governed boundary.

## Internal structure

Managers, Engines, and Access components follow the shared [component internal handler pattern](../../the-method/project-design/service-implementation-handlers.md). Each component keeps its handler implementation types in its own `Internal/Handlers/` directory. The pattern standardizes placement, DI creation, and dispatch while preserving component-specific responsibilities.

- Manager handlers coordinate Access and Engine calls. Their control flow uses `if/else` and loops; business rules and transformations belong in Engine handlers.
- Engine handlers perform small, stateless business-rule or transformation steps.
- Access handlers own resource and storage details. Generic Access operations route by an explicit `typeof(T)` switch and use DI to create the selected handler.
- Handlers remain implementation details; they do not expand contracts or bypass the component hierarchy.
- Component responses carry `Success`, `ErrorsCollection`, and `FaultsCollection`. `Success` is the operation outcome and is not inferred from collection emptiness.
- Dependency injection and lifecycle rules must preserve component boundaries.
- The IFX Application Architect owns the suite-local IFX design. The SA approves cross-component changes and identifies the affected components.

## Volatility ordering

The rate of change is highest in Clients and lowest in Access components: Client > Manager > Engine > Access. Boundaries exist to contain this volatility.

## Change rule

A Developer must not bypass a boundary to reuse convenient code. Escalate reuse or extraction needs to the owning Application Architect. Cross-component sharing requires an approved design and PM-orchestrated work.

For potential matches follow [IFX reuse escalation](../../software-delivery-governance/workflows/ifx-reuse-escalation.md). Pause dependent implementation for approved shared work. The PM follows the reassignment procedure before waking a paused Developer.

## Stop conditions

Stop and message the owning Application Architect when:
- the work requires an unapproved dependency;
- a component must call through another component's internals;
- existing code cannot be reused without violating ownership;
- the implementation conflicts with the System Design or Detailed Design;
- the implementation conflicts with the code quality or coding standards.
