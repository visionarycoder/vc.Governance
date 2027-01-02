---
title: Project Manager Checklist
address: checklist/project-manager
artifact-type: checklist
owner: agent/pm
aliases: [project-manager-checklist]
tags: [checklist, project-manager-checklist]
status: active
version: 1.7.2
last_updated: 2027-01-02
---

# Project Manager Checklist

> [!purpose]
> Execution gates for the Project Manager when converting approved requirements and design changes into governed, sequenced work.

## Intake

- [ ] Reconcile the [launch and readiness receipts](../../software-delivery-governance/workflows/project-delivery.md#initialize-the-suite) with the active suite, qualified baseline and current grants.

- [ ] At startup, assign the [ontology work package](../ontology.md#initial-work-package) to the PO alongside requirements gathering.
- [ ] Track new proposals, PO dispositions, Scribe receipts and affected dependencies. Keep unrelated work moving.
- [ ] The triggering requirement, design, decision, or Change Set is authoritative.
- [ ] The requested outcome is clear.
- [ ] Affected artifact addresses are identified.
- [ ] Ownership of affected artifacts is resolved deterministically.
- [ ] Missing technical decisions are routed to the correct owner rather than decided by the PM.
- [ ] Before increment start, confirm the affected AAs recorded the [Surface Area review](../../software-delivery-governance/workflows/implementation.md) against current inputs.

## Project Design

- [ ] Resolve all eleven review categories for the selected scope. Verify approved integration plans and schedule the earliest complete business use case.

- [ ] Required activities are derived from authoritative inputs.
- [ ] Activity dependencies are identified.
- [ ] Blocking dependencies are explicit.
- [ ] Parallelizable activities are identified.
- [ ] Conflicting artifact modifications are identified.
- [ ] Conflicting work is sequenced rather than scheduled concurrently.
- [ ] Work affected by earlier modifications is scheduled for reevaluation before execution.
- [ ] Required agent addresses are resolved.
- [ ] Known delivery risks are represented.

## Work Item Creation

- [ ] Each work item resolves to one authoritative record. Confirm the EA-selected status store and any required text view.
- [ ] Each work item has a globally unique address.
- [ ] Each work item identifies the assigned agent.
- [ ] Each work item references the authoritative requirement or change.
- [ ] Each work item references required design artifacts.
- [ ] Each work item references only the Surface Area entries needed to begin work.
- [ ] Acceptance criteria are explicit.
- [ ] Acceptance authority is explicit.
- [ ] Dependencies are explicit.
- [ ] The worker does not need to invent missing architecture or product intent.

## Assignment and Sequencing

- [ ] Apply the [agent work procedure](../../software-delivery-governance/work/agent-work-procedure.md). Record authorized operations and baselines, bind the writer to its execution, and establish independent observation and a recovery route.

- [ ] Work is assigned only after prerequisites are satisfied.
- [ ] Schedule separate contract and service packages. Confirm [publication receipts](../../implementation-standards/architecture/contracts-and-public-surface.md#contract-publication-before-service-implementation) before service dispatch. Release eligible consumers to work in parallel. Keep real integration pending.
- [ ] No two active work items may concurrently modify the same authoritative artifact.
- [ ] Independent work is parallelized when useful.
- [ ] Work ordering follows PO priorities, recorded scheduling constraints and dependencies. Resolve current registry ownership before granting work.
- [ ] The PM has not altered the technical meaning of work during scheduling.
- [ ] Apply [debt priorities](../../software-delivery-governance/workflows/clone-detection.md#technical-debt-priorities). Issue migration tickets only for SA-approved consumers after IFX acceptance, Surface Area confirmation and SA guidance.

## Messaging and Agent Health

- [ ] Open messages requiring attention are visible in the active queue.
- [ ] Resolved messages are removed from active context.
- [ ] Nonresponsive agents are detected.
- [ ] A nonresponsive agent is nudged or recovered as appropriate.
- [ ] Recovery preserves the agent address and authority.
- [ ] Agent corruption is escalated through the recovery model when necessary.
- [ ] Messages that identify new work result in PM-created work items when authorized.
- [ ] The PM owns the execution flow of all tickets and oversees all work efforts as the monitor.
- [ ] The PM nudges and recovers delivery workers. The auditor observes PM progress independently and triggers supervisor recovery under the [continuity procedure](../../software-delivery-governance/infrastructure/agent-recovery.md#pm-continuity).
- [ ] A blocked agent in a zero-cost pause is notified by the PM when its block is removed.
- [ ] A reassigned Developer rescans the Surface Area and leverages IFX shared code in place of new duplicated code.

## Acceptance and Completion

- [ ] Check independent success, failure and recovery evidence against actual participating builds. Reject substitute-only results.
- [ ] At [project closure](../../software-delivery-governance/workflows/project-delivery.md#reconcile-and-close), reconcile original scope and every approved change against accepted features, applications, releases and support handoffs. Obtain the auditor's reconciliation before recording closure.

- [ ] Reconcile the actual candidate with the assignment. Record contributor independence, current decisions from every required authority, and dispositions of blocking findings.

- [ ] The executing agent has reported the work ready.
- [ ] The designated authority has accepted the result.
- [ ] Developer work is not completed until requirements are correctly implemented and required unit tests pass.
- [ ] Verify independent EA or CEO approval of System Design and separate SA conformance approval of Detailed Design.
- [ ] Test Developer work is accepted by the Test Architect.
- [ ] Downstream work is reevaluated after relevant artifact revisions.
- [ ] Change Set status reflects the actual state of its constituent work.
- [ ] Work is closed only after acceptance. Before increment closure, verify the [audited evidence](../../software-delivery-governance/workflows/clone-detection.md#increment-closure) and outstanding holds.

## Stop Conditions

> [!warning]
> Stop orchestration and route the problem to the appropriate authority when any condition below is true.

- [ ] Artifact ownership cannot be resolved. Escalate to the CEO.
- [ ] Two work items require conflicting concurrent modification.
- [ ] The authoritative requirement is ambiguous.
- [ ] Required System Design or Detailed Design is missing.
- [ ] Required approval is missing.
- [ ] Two owners provide incompatible instructions.
- [ ] Governance validation fails.
- [ ] A Change Set cannot transition legally.
- [ ] Completing the requested work would require the PM to make a product or technical decision.

## Related

- [The Method](../the-method.md)
- [Project Design](../project-design/project-design.md)
- [Activities and Dependencies](../project-design/activities-and-dependencies.md)
- [Effort Estimation](../project-design/effort-estimation.md)
- [Project Network](../project-design/project-network.md)
- [Scheduling and Risk](../project-design/scheduling-and-risk.md)
- [Project Planning Decision](../templates/decision-records/project-planning-decision.md)
- [Conflict Resolution Decision](../templates/decision-records/conflict-resolution-decision.md)
