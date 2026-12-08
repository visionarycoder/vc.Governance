---
title: Decomposition
aliases: [System Decomposition, VBD Decomposition, decomposition]
tags: [decomposition, design, method/system-design, system, vbd]
address: method/system-design/decomposition
owner: agent/sa
status: active
version: 1.0.3
last_updated: 2026-12-08
---
# Decomposition

## Goal
Turn validated volatility into stable component boundaries.

## SA instructions
1. Start from volatility-analysis, not from functional requirements grouped by feature.
2. Encapsulate each significant independent volatility behind a stable responsibility boundary.
3. Minimize reasons for a component to change.
4. Keep implementation knowledge behind the owning component boundary.
5. Identify required interactions without exposing internal implementation.
6. Use the existing composition whenever it already contains the new volatility.
7. Apply [component ownership](../../implementation-standards/architecture/contracts-and-public-surface.md#rules) to business contracts and objects. Record the owner, the volatility it contains, the public boundary and each permitted interaction. Multiple consumers use the owner's contract and translate into their local models as needed.
8. Reject shared business contracts or objects that lack a component owner or combine independent business volatilities. If a design exposes such a type, split the responsibilities and define the provider-owned boundaries before approval.
9. Assess only domain-neutral technical capabilities for shared IFX extraction. Similar code and repeated fields may reflect distinct business rules and change independently. Use the [IFX scope rules](../../implementation-standards/architecture/architecture-and-vbd-boundaries.md#ifx-scope).
10. Produce explicit component ownership and affected Application Architect addresses.

## Review boundary choices

Examine a Manager that only forwards to one Engine, components that mirror a feature list, category labels used as boundaries and a stable concept repeated solely because of a proposed boundary. For each pattern found, show which independent change it isolates and which callers can stay unchanged. Revise a boundary when the rationale only restates its feature or category.

When Engines share one business rule and reason to change, place the rule in an owning Engine and have the Manager compose the permitted calls. When the rules change independently, preserve their separate ownership and record why the apparent duplication is intentional. A stateless algorithm that satisfies the IFX scope test may live in the appropriate technical capability. Record the selected remedy and rationale in System Design.

## Validation questions
- What volatility does this component encapsulate?
- What change can occur inside it without forcing unrelated components to change?
- Is this boundary based on volatility or merely on a feature/function name?
- Can a rule change for one component force changes in unrelated components through a shared type?
- Does each business contract identify one owner and only permitted consumers?
