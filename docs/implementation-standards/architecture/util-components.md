---
title: Util Components
address: standard/implementation/util-components
type: implementation-standard
owner: agent/sa
status: active
tags: [util-components, implementation, standards]
aliases: [util-components, utilities]
version: 1.0.2
last_updated: 2026-12-08
---

# Util Components

## Definition

A Util handles a cross-cutting technical capability shared across the suite. Choose a static helper, a wrapper around an external subsystem, or a single entry library backed by a private VBD stack when the capability needs those internal boundaries.

## Rules

- A Util must not contain business-related content.
- A Util is named `Suite.Util.<Capability>` (for example `Suite.Util.Json` or `Suite.Util.Clock`).
- A Util may hide a complete VBD stack (Manager, Engine, Access) behind a single entry library. Consumers reference the entry library. Any hidden Access component owns its resource and follows the [Access rules](../data-and-security/data-access-standards.md#rules) within the Util.
- Every component type may call IFX and any Util.

## Ownership

- Each Util has exactly one durable Application Architect and one developer agent.
- The developer agent is tightly coupled to its Util and does not implement work for other Util or component code.
- The Application Architect owns the Util's public surface and the decision of what belongs in it.
- The Util may own process-local technical state such as retry counters or a derived cache when losing it leaves the authoritative records and business invariants intact. Record its owner and reset behavior. Route authoritative state through its owning Access component.

## Suggested project shape

```text
Suite.Util.<Capability>/                  # entry library (only visible project)
  <internal VBD stack, if any>            # hidden behind the entry library
Suite.Util.<Capability>.UnitTests
```
