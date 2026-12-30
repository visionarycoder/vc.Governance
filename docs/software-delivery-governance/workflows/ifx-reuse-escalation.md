---
title: IFX Reuse Escalation
address: governance/workflows/ifx-reuse-escalation
type: governance
owner: agent/ceo
status: active
aliases: [ifx-reuse-escalation]
tags: [governance, ifx, reuse, escalation, workflow]
version: 1.4.0
last_updated: 2026-12-29
---

# IFX Reuse Escalation

## Evaluate the match

A Developer who discovers a potential match during planning sends the evidence to the owning AA for read-only review. Reuse a suitable local implementation under the approved plan. Route shared candidates and independent [analyzer findings](clone-detection.md) to the suite-local IFX AA. Record why a match should be dismissed, handled locally or shared. A possible match alone never authorizes an extraction. Check the proposed responsibility, API and dependencies against [IFX scope](../../implementation-standards/architecture/architecture-and-vbd-boundaries.md#ifx-scope). Dismiss IFX extraction for business contracts, domain objects and rules. Route legitimate changes to their component owners. Document independent volatility when retaining similar code. Record the [architectural disposition](clone-detection.md#architectural-resolution) before releasing a pause that depended only on that proposal. A rejected IFX extraction leaves the underlying duplicate finding open until a justified resolution exists. Require fresh admission checks.

## Approve and deliver shared code

1. The IFX AA proposes the reusable technical responsibility, existing sources and expected consumers to the SA. Record the technical reason it changes and how its API and dependencies remain independent of business components. The SA approves or rejects the cross-component change, records the exact affected components, dependencies and migration constraints, and decides whether the System Design needs revision. Submit any revised System Design for independent [EA or CEO approval](../../the-method/system-design/design-validation.md#completion). An unchanged design needs a recorded rationale.
2. For approved reuse the PM pauses dependent implementation, creates the IFX work package and arranges independent test work. Keep the source references and technical debt decision together. The PM cannot choose, add or remove consumers. Route scope changes back to the SA.
3. The IFX AA owns the suite-local IFX Detailed Design and technical APIs. After SA conformance review and IFX AA plan approval, the IFX Developer implements the shared capability. The TA defines regression coverage and independent Test Developers implement it. Complete verification and acceptance. Confirm that the accepted revision is available to consumers and discoverable in the authoritative [Surface Area](../artifacts/surface-area.md).
4. **Only after step 3** may the SA issue migration guidance to affected component AAs. The PM then creates and dispatches migration tickets for exactly the approved components. Each AA owns its Detailed Design revisions and implementation plan review. The SA checks conformance. Component Developers migrate callers and remove redundant code under their assignments.
5. Independently verify every migration, reconcile the Surface Area and close the linked debt only after all affected components are accounted for. After prerequisites clear, the PM reconciles and reassigns paused work under fresh execution IDs before notifying dependent Developers. They rescan the current Surface Area and use the accepted IFX implementation. Never leave an agent waiting on a dismissed match.

## Scope

The suite-local IFX under `src/ifx/` may consume the universal `vc.Ifx` library. Keep suite business behavior and contracts in their owning components. Suite agents have read-only access to `vc.Governance`, `vc.Agentic`, `vc.Ifx` and `vc.Lingua`. A suite ticket cannot authorize upstream changes. Keep separate assignments, independent acceptance and [LSI evidence](../validation/logical-software-integrity.md) throughout.
