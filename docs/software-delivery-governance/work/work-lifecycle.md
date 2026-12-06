---
title: Work Lifecycle
address: governance/work/work-lifecycle
type: governance
owner: agent/ceo
status: active
aliases: [work-lifecycle]
tags: [governance, work-lifecycle]
version: 1.3.2
last_updated: 2026-12-05
---

# Work Lifecycle

The [transition table](../../../templates/project-delivery/transitions.json) is embedded in the Governance validator. Unknown edges are denied. The harness resolves the actor from the current registry, applies the [agent work procedure](agent-work-procedure.md) and supplies observed receipts to `vc.Governance.WorkLifecycle.Check`. Only the Scribe commits authorized changes. The PM records acceptance on behalf of the workflow after independently retrieving the authorities' decisions. The PM cannot make those decisions.

| Transition | Conditions beyond the table |
| --- | --- |
| Create or define | Use the stable work address, current launch and ready gate. Initial ontology and discovery intake belong to the isolated startup procedure. |
| Assign | Select eligible work by PO priority, dependency readiness, capacity and risk. Bind the exact work kind, current generation, actor, execution, permitted effects, approved plan, owner, intended outcome, preservation criteria and each completed prerequisite revision. Dispatch and claim use this Assigned revision. Retain the reason for passing over a higher priority item. |
| Start and submit | Only the assigned worker may request these changes. Recheck the observed plan, grant, dependency graph and execution. Require the authenticated worker's confirmation of the exact assignment, understood outcome and complete set of preservation criteria to start. Freeze the candidate on submission. |
| Accept and complete | Reconcile the unchanged candidate with independent reviews and tests, including evidence for each approved preservation criterion. Verify applicable LSI, publication, delivery and audit evidence. Recheck at closure. |
| Block and resume | Immediately withhold access on uncertainty. PM records the reason and revocation even during a hold. Reopening completed work also requires invalidation. Record the responsible owner's resolution of a material clarification, reconcile the original execution, redefine and reassign under a fresh execution. Never restore a suspended execution. |

Use `planning` only for prerequisite research, design and planning. From assignment onward require the [design prerequisite](../workflows/project-delivery.md#dispatch-before-implementation) for design work. Classify remaining work as `contract`, `service`, `implementation`, `verification`, `operations` or `integration`. Bind the classification to the approved assignment. From assignment onward require planned evidence for non-planning work and published dependencies for service work. Integration acceptance and completion require the integrated gate. Contract work can close independently of publication. Consumer assignments still require the publication receipt. Project closure requires the separate [full inventory decision](../workflows/project-delivery.md#reconcile-and-close).

The protected host checks live holds, contributor independence, authorization, authoritative inputs and the authenticated origin of each address@revision. Resolve a receipt that covers multiple decisions to the complete set. Refuse stale observations. Supply the harness observation and PM generation on every edge. Use one serialized writer per suite and an atomic expected-revision check. Store the notification target with the mutation. Deliver by receipt ID and retry unconfirmed deliveries without repeating the mutation. The PM wakes eligible dependents only after confirmation.

The protected host resolves the planning purpose from its assignment. Pass the design classification to the lifecycle gate selection and check. From assignment onward the lifecycle requires a design receipt for that classification. The adapter verifies the receipt against the current protected scope and published ontology.

Baseline lifecycle: `Requested -> Defined -> Assigned -> In Progress -> Ready for Review -> Accepted -> Completed`. `Blocked` is available when action is required before progression.

Use the [agent work procedure](agent-work-procedure.md) to authorize implementation, pause affected work, and enforce acceptance and closure.
