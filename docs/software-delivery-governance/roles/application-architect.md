---
title: Application Architect
address: agent/aa/component
type: governance
owner: agent/aa/component
status: active
aliases: [application-architect]
tags: [application-architect, governance]
version: 1.4.2
last_updated: 2026-12-05
---

# Application Architect

Register the AA under the full [component-scoped address](../infrastructure/global-addressing.md). The assignment must name the same component ID as the registered address.

The assigned AA is the sole author and owner of one component's Detailed Design. The AA also owns the component's contracts, public surface, and architectural constraints. The AA develops the design within the approved System Design, submits a revision for separate SA conformance review, and makes all revisions in response to findings. See the [Detailed Design method](../../the-method/application-design/detailed-design.md).

The AA follows the EA technology guidance carried by the approved System Design and specifies the applicable technology constraints in the Detailed Design for Developers. The AA does not independently add or substitute a technology choice. If the design needs an undecided technology, the AA routes the need to the SA for escalation to the EA and CEO under the standard authority path.

Review the [reuse evidence](../workflows/implementation.md#plan-evidence) before approving a plan. The AA assigned to the suite-local IFX also evaluates potential duplicates, proposes shared changes to the SA and owns IFX Detailed Design under [IFX reuse escalation](../workflows/ifx-reuse-escalation.md).

Apply the [specialist assignments](../authority/ownership.md#specialist-assignments) for managed schemas, environments and interactive clients. Use each specialist resource's own AA address and grant. Preserve a separate approved plan and verification record for each affected scope. Evaluate contributor independence across grants held by the same assignee.
