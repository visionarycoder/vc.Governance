---
title: Component Internal Handler Pattern
address: method/project-design/service-implementation-handlers
type: method
owner: agent/sa
status: active
aliases: [service-implementation-handlers, component-internal-handlers]
tags: [components, handlers, implementation, vbd]
version: 1.2.0
last_updated: 2026-12-03
---

# Component Internal Handler Pattern

## Purpose

Managers, Engines, and Access components use one shared pattern to keep public component operations separate from their internal implementations. The pattern governs handler creation, placement, and dispatch. It does not make the three component types perform the same activity.

Handlers are separate implementation types under the component's `Internal/Handlers/` directory. A component operation routes to its handler and obtains the handler instance through dependency injection (DI). The operation method contains routing and delegation; it does not contain the handler's implementation.

## Responsibilities

The AA defines component-local handler interfaces, mappings and failure behavior in Detailed Design. The Developer implements dispatch and DI registration. The AA checks the implementation against that design. The TA defines verification for supported routes, missing registrations and unsupported types. An independent Test Developer implements those checks. Use the existing Surface Area for discoverability. Escalate changes affecting component boundaries or cross-component contracts to the SA.

## Placement and visibility

```text
<Component>.<Capability>.Service/
  <Component>.<Capability>.cs
  Internal/
    Handlers/
      <BusinessActivity>Handler.cs
```

- Keep internal handlers within their owning component service project and out of its public contract. Surface Area records their capability, source location, dependencies, and reuse candidates as explicitly internal implementation entries; it provides discoverability, not permission to depend on another component's internals.
- Register handlers at the component or host composition root.
- Resolve the selected handler through DI. Keep its implementation in the separate handler type.
- Do not use handlers to bypass the approved component call hierarchy.

## Surface Area and shared-code reuse

Before writing a handler, inspect Surface Area and existing component code for a matching implementation or helper. Reuse suitable code inside its owning component. If multiple components need the same implementation, request the suite-local IFX Application Architect to assess and extract it into the application suite's IFX library. Follow the governed IFX reuse-escalation workflow; do not call another component's private handler or copy its implementation.

## Manager handlers

A Manager handler coordinates a business workflow. It obtains data through Access contracts and delegates business rules and transformations to Engine contracts.

Manager control flow uses sequential calls, assignments, returns, `if/else`, and loops. Branch on returned component outcomes with `if/else`. Use loops when processing or comparing multiple data objects. Do not put calculations, business rules, transformations, or complex decision logic in a Manager; put those steps in an Engine handler. A Manager does not use `switch` for business decisions.

## Engine handlers

Engine handlers implement small, focused steps that apply a business rule or transformation. Keep each handler within its assigned Engine capability. Engines remain stateless and do not own resource access. Split complex logic into the small Engine steps required by the accepted design; keep workflow orchestration in the Manager.

## Access handlers and type routing

Access handlers contain details of communicating with the underlying resource or storage mechanism. The component operation method routes to the handler for the requested business type and operation; resource-specific implementation remains in the handler.

For generic operations such as `GetAsync<T>(request, cancellationToken)`, use an explicit switch on `typeof(T)` to select the matching handler, then use DI to create the selected handler instance. Apply the same routing pattern to `FindAsync<T>`, `SaveAsync<T>`, `DeleteAsync<T>`, and other approved operations. Unsupported types must fail clearly through the operation's response contract.

Operation verbs and type nouns follow the project ontology. Use CRUD terms only when the business ontology uses those terms.

## Component outcomes

Component operation responses use the Ifx response contract: `Success`, `ErrorsCollection`, and `FaultsCollection`.

- `Success` reports whether the activity's required outcome was achieved.
- Do not infer `Success` from collection emptiness. A successful activity may return faults for secondary failures; a fault may also make the activity unsuccessful.
- Managers use `Success` to select the next workflow step and preserve or report returned errors and faults as required by the design.

## Example: Access operation router

This example shows routing and DI activation; handler behavior remains in its separate type.

```csharp
public async Task<ComponentResponse<T>> GetAsync<T>(
    GetRequest request,
    CancellationToken cancellationToken)
{
    Type handlerType = typeof(T) switch
    {
        var type when type == typeof(Customer) => typeof(GetCustomerHandler),
        var type when type == typeof(Order) => typeof(GetOrderHandler),
        _ => throw new NotSupportedException($"No Get handler is registered for {typeof(T)}.")
    };

    var handler = (IGetHandler<T>)serviceProvider.GetRequiredService(handlerType);
    return await handler.HandleAsync(request, cancellationToken);
}
```

## Related

- [[architecture-and-vbd-boundaries]]
- [[dependency-injection-and-lifetimes]]
- [[contracts-and-public-surface]]
- [[ontology]]
- [Developer Agent](../../software-delivery-governance/roles/developer.md)
