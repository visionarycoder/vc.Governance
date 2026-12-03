---
title: Agent Work Procedure
address: governance/work/agent-work-procedure
type: governance
owner: agent/ceo
status: active
aliases: [agent-work-procedure]
tags: [governance, work, acceptance]
version: 1.5.0
last_updated: 2026-12-03
---

# Agent Work Procedure

The application suite hosts its coding harness and agent runtimes and controls the authoritative project records. Its harness fulfills the PM role. Owners authorize suite Markdown and [status record](../artifacts/status-records.md) updates through the [Scribe](../roles/scribe.md), the suite’s exclusive writer for those records. Apply this procedure to each authoritative work item. Keep the records with the project's existing work item, Change Set, decisions, messages, and verification evidence. Artifact owners make decisions in their domains. The PM enforces sequencing and records the resulting state.

Apply the [mandatory LSI development gates](../validation/logical-software-integrity.md#mandatory-development-gates) before enabling writes, accepting a candidate, integrating, closing or releasing work. A worker may request a transition. Only the harness applies it after checking independently obtained evidence. Never treat the submitted manifest or a reviewer assertion alone as proof.

## Define and assign

Before assignment, the PM records the work item and Change Set addresses, purpose, assigned agent, current runtime, authoritative inputs and starting revisions, acceptance criteria, and required reviewers with their decision responsibilities. Distinguish artifacts the worker may read, artifacts for which it may propose changes, and artifacts it may modify. For modifications, record the allowed operations and logical record addresses or bounded file paths. Include permitted creations, deletions, rename destinations, and external actions where applicable. Resolve the [registry](../authority/ownership.md#suite-registry), PO priority, security impact, deployment impact and overlapping assignments before granting write access. Identify applicable reviews and record reasons for exclusions. Escalate unclear ownership directly to the CEO.

Assign a unique execution identifier for this assignment. The harness binds the persistent agent address, runtime identity, parent, execution identifier, and effective permissions using its own dispatch records. A subagent inherits at most the delegated scope and returns proposed work to its parent. Record everyone who produced or modified a deliverable, including subagents. The harness attributes actions from the executing session. An identity field supplied by the worker alone is insufficient evidence.

## Authorize implementation

An assigned Developer, DevOps Developer or Test Developer may inspect the Surface Area, read existing code, and prepare a plan. Keep planning artifacts separate from permission to write implementation artifacts. For application implementation the AA approves the plan. For delivery automation and operational work the DevOps Architect approves the plan. For tests and test infrastructure the TA approves the Test Developer's plan. Record the responsible architect's approval of the exact implementation plan revision and its input baseline before enabling implementation writes. A scope expansion, changed design constraint, new dependency, or materially different implementation approach pauses the affected work. The owner resolves the decision, the responsible architect approves the revised plan, and the PM records any revised assignment before resumption.

Exclude test writes from both application and DevOps implementation assignments. Before assigning test work, compare the Test Developer and all contributors against all application and DevOps contributors for the behavior under test. Reject overlap even across execution IDs, role changes, generators or delegated work. Deny test changes from production assignments, including changes embedded in production files or build configuration. Reconcile actual changes and contributor history again before accepting evidence. Route test needs to the TA through the PM.

## Observe work and reconcile scope

At each consequential action, the harness checks the active assignment, execution identifier, ownership, and permitted operation. Record the work item, actor, runtime, parent where applicable, operation, target, time, outcome, and associated revision or evidence reference. Cover artifact writes, delegation, approvals, external side effects, rejected attempts, and lifecycle transitions. The harness maintains this record outside the worker's write authority.

At review submission and again before closure, compare the starting baseline with the actual candidate independently of the worker's change list. Include added, modified, deleted, renamed, and newly created untracked deliverables. Reconcile status receipts against the actual store revisions and approved transitions. Check both ends of a rename and reconcile observed external actions with their authorization. Preserve the observed changes and report any mismatch as a blocker to the PM and affected owner. Pause the affected work until its disposition is recorded and the candidate is reconciled again. For example, a Manager assignment that changes an Engine contract requires the Engine contract owner's decision and a revised assignment before that change can be accepted.

If the consuming harness cannot mediate or independently observe a required action, or cannot durably record it, suspend that capability and block the affected work. Before dispatch, activate the independent Governance Auditor and suite supervisor under [PM continuity](../infrastructure/agent-recovery.md#pm-continuity). Loss of PM oversight or evidence integrity must surface through that route even when the PM cannot send a message. Record the gap, reconcile the last trustworthy baseline with actual state, and obtain the responsible owner's disposition before resuming.

## Pause, recover, and reassign

Maintain one active writer for each assignment and sequence concurrent modifications to the same authoritative artifact. On pause, reassignment, or recovery, invalidate the prior execution identifier before granting another writer access. Check the identifier at the point a write or decision takes effect, including queued results. Reject late writes from a superseded runtime and record the rejection. The PM reconciles in-flight actions and discrepancies before issuing a new identifier. The replacement retains the persistent agent address and contributor history. An unresolved external action stays blocked until the actual outcome is established.

## Review and close

At Ready for Review, freeze the candidate revision or content digest and the applicable input revisions. Verify each reviewer's role against the assignment. For independent review, compare the reviewer and its delegation lineage with the contributors to the reviewed work. Reject self-review, review by a contributing subagent, or review delegated back to the producing agent. A restart preserves the contributor relationship. A shared PM dispatcher may schedule independent roles.

For implementation review, the PO decides use-case and feature conformance, the SA decides System Design conformance, the owning AA decides Detailed Design and applicable implementation-standard conformance, the EA decides conformance to existing technology decisions, and the TA reviews test implementation and accepts verification evidence. The Security Architect assesses security and privacy conformance. The DevOps Architect reviews affected delivery and operations work. Check independent audit holds before transitions. For other work use the acceptance authorities specified by its governing workflow. Record each required decision with reviewer address and runtime, role, reviewed revision, disposition, findings, and evidence reference. Route findings to the responsible owner.

The AA identifies which standards apply to the changed components. For Manager, Engine, or Access code, check handler placement and DI, Manager orchestration, Engine rule steps, Access type routing and resource ownership, contract vocabulary, and the meaning of Success when faults occur. Record findings against the affected code and a disposition for each applicable check.

Only the designated authorities accept their areas. The PM closes the work after independently reconciling scope, collecting all required approvals for the candidate, and confirming resolution of blocking findings. Prerequisite research, design, and planning items close when their own workflow acceptance criteria are met. The PM records their accepted outputs as inputs for downstream work. Implementation acceptance and final Change Set closure require verified LSI evidence for the applicable scope and revision. A rejection, missing evidence, or stale approval keeps the item open. If the candidate changes, reopen affected reviews and verification. Each still-applicable reviewer must explicitly reaffirm or replace its decision against the final candidate. Preserve prior decisions and the reason work resumed.

## Related guidance

- [Work acceptance](work-acceptance.md)
- [Logical Software Integrity](../validation/logical-software-integrity.md)
- [Authority and escalation](../authority/authority-and-escalation.md)
- [Component internal handler pattern](../../the-method/project-design/service-implementation-handlers.md)
