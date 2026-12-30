---
title: Agent Work Procedure
address: governance/work/agent-work-procedure
type: governance
owner: agent/ceo
status: active
aliases: [agent-work-procedure]
tags: [governance, work, acceptance]
version: 1.9.0
last_updated: 2026-12-29
---

# Agent Work Procedure

The application suite hosts its coding harness and agent runtimes and controls the authoritative project records. Its harness fulfills the PM role. Owners authorize suite Markdown and [status record](../artifacts/status-records.md) updates through the [Scribe](../roles/scribe.md), the suite’s exclusive writer for those records. Apply this procedure to each authoritative work item. Keep the records with the project's existing work item, Change Set, decisions, messages, and verification evidence. Artifact owners make decisions in their domains. The PM enforces sequencing and records the resulting state.

Apply the [mandatory LSI development gates](../validation/logical-software-integrity.md#mandatory-development-gates) before enabling writes, accepting a candidate, integrating, closing or releasing work. A worker may request a transition. The harness checks independently obtained evidence and routes the authorized request to the Scribe for the sole durable write. Never treat the submitted manifest or a reviewer assertion alone as proof.

## Runtime enforcement

Before normal work require [qualification](../validation/integration-requirements.md#qualification-evidence) of the exact suite configuration. The suite may use one harness with subagents, several harnesses on one host or workers across platforms. Bind each runtime to its own identity and the same suite authority records. Allow exactly one active PM generation across the suite. If a participant cannot confirm current authority, it must suspend consequential actions. A common host, agent name or session restart grants no authority.

| Enforcement point | Required check and effect |
| --- | --- |
| Dispatch and delegation | The suite authenticates the harness, runtime and execution from its own dispatch records. Bind the assignment, PM generation, contributor lineage, owner grant, approved inputs and permitted operations. Deny missing, conflicting, stale or expanded scope. |
| Mutation or external action | Resolve the actual target, including both endpoints of a rename. At the point of effect confirm current authority, expected revision, approved plan, applicable ownership and writer constraints, and absence of blocking holds. Deny before changing state if any check fails. Cover direct writes, queued requests, generated files, delegated work and tools. |
| Verification and review | Obtain the candidate and run evidence independently. Reject contributor approval, unsourced claims and mismatched revisions under the [LSI gates](../validation/logical-software-integrity.md#mandatory-development-gates). |
| Status, approval and release | Check the authorized transition and required evidence against the current target. Enforce the Scribe's exclusive writes, record owner and authorizer separately, and reject obsolete or replayed grants. |
| Reconciliation | Compare actual effects with authorized actions. Preserve unauthorized attempts and discrepancies, pause affected work and notify the PM and Governance Auditor. Follow [independent recovery](../infrastructure/agent-recovery.md#pm-continuity) if the PM is unavailable. |

Record the request and decision durably before applying an effect. Capture the resulting revision or observed failure afterward in append-only evidence outside worker control. Include a unique action ID, trusted time, originating identity, assignment, operation, target, expected revision, decision and reason. A repeated ID with the same request returns its recorded result. Reject conflicting reuse. Reconcile an interrupted effect before retrying. Missing authority, mediation or evidence blocks the operation. A prompt, a worker log or a later diff alone cannot enforce a write boundary.

## Define and assign

Before assignment, the PM records the work item and Change Set addresses, purpose, assigned agent address, authoritative inputs and starting revisions, acceptance criteria, and required reviewers with their decision responsibilities. Record every Agentic skill the work invokes from the [role-skill capability map](../authority/role-skill-capabilities.md), which denies any citation outside the role's allow-list. Distinguish artifacts the worker may read, artifacts for which it may propose changes, and artifacts it may modify. For modifications, record the allowed operations and logical record addresses or bounded file paths. Include permitted creations, deletions, rename destinations, and external actions where applicable. Resolve the [registry](../authority/ownership.md#suite-registry), PO priority, security impact, deployment impact and overlapping assignments before granting write access. Identify applicable reviews and record reasons for exclusions. Escalate unclear ownership directly to the CEO.

At dispatch, issue a fresh execution identifier for this assignment. The harness binds the suite, [persistent agent address](../infrastructure/agent-identity-and-persistence.md), activation ID, runtime identity, parent, execution identifier and effective permissions using its own dispatch records. A subagent inherits at most the delegated scope and returns proposed work to its parent. Record everyone who produced or modified a deliverable, including subagents. The harness attributes actions from the executing session. An identity field supplied by the worker alone is insufficient evidence.

At dispatch and claim, resolve the same current Assigned revision, recipient, owner, scope, plan, starting inputs and completed prerequisites from the protected work journal. Bind the assignment to the approved intended outcome, exact instructions, and behavior that the worker must preserve. Give each preserved behavior an identifier, expected observable behavior, and TA verification criteria. Record an explicit empty set when no preservation criteria apply.

Before In Progress, the worker confirms the exact assignment, explains the understood outcome, and acknowledges all approved preservation criteria under the active execution. Carry that confirmation receipt into the start transition. Delivery, a reply, and automated advisory output preserve their own dispositions. The journal records independent review and work completion.

If the outcome, authority, or expected behavior is materially ambiguous, the worker sends a clarification to the PM and ceases consequential work. The PM records the block and obtains a decision from the designated owner. Bind that decision to the original assignment and the journal resolution before issuing a fresh assignment and execution. Repeat design and plan approvals for affected scope or inputs. Follow [authority and escalation](../authority/authority-and-escalation.md) when the owner lacks decision authority or the decision is reserved to the CEO.

### Optional role modules

The PM may select guidance from the suite's adopted Agentic revision. Resolve the role and any specialty from the registered assignee and approved scope. Apply the [role-skill capability map](../authority/role-skill-capabilities.md) to each skill invoked. Before approval, verify that each skill the assignment needs is allowed for the assignee. A link to another role's skill can inform a handoff. If required work cannot be completed within the assignee's capabilities, assign it separately to an authorized role or resolve the gap before dispatch. The current grant, ownership, approved plan, prerequisites, and preservation criteria govern the work.

Before approval, include the selected module IDs, SHA-256 digests of the exact guide bytes, and the guides in the assignment instructions. Include the base role guide when the specialty uses it. Record the adopted Agentic revision and the SHA-256 of the complete UTF-8 message in the assignment record. The Agentic host uses the existing `messageSha256` field for the complete message digest. Deliver the same approved instructions to manual workers and managed dispatchers. Assignments without module selection use their ordinary instructions and skill citations.

At dispatch, claim, and retry, bind the exact approved instructions to the current assignment revision and worker. If a module, guide, or instruction changes, hold affected work and reconcile the assignment. Preserve the earlier message and decision. Obtain the required approvals on the revised instructions and issue a fresh execution before resumption.

## Authorize implementation

Enforce [duplicate prevention](../workflows/clone-detection.md#mandatory-prevention) in addition to plan, ownership, contract and integrity checks. Require intent discovery during planning and a live reservation before isolated drafting. Restrict worker access to proposals. Apply only the host-authorized change at the [write boundary](../workflows/clone-detection.md#before-and-after-each-write). A disconnected candidate, delegated task or recovery action cannot bypass these conditions. A planning grant does not permit a source edit.

Before granting writes to any Developer, DevOps Developer or Test Developer, the harness verifies the [increment review and five plan answers](../workflows/implementation.md#plan-evidence) against the current inputs. Deny missing, stale or rejected plans and enforce [debt priorities](../workflows/clone-detection.md#technical-debt-priorities) at dispatch and at the point of effect. Allow authorized assessment and correction of the blocking condition. Keep planning artifacts separate from permission to write implementation artifacts. Resolve the plan approver and implementer from [ownership](../authority/ownership.md#resolving-instructions), including database, infrastructure and client assignments. Record the responsible architect's approval of the exact implementation plan revision and its input baseline before enabling implementation writes. A scope expansion, changed design constraint, new dependency, or materially different implementation approach pauses the affected work. The owner resolves the decision, the responsible architect approves the revised plan, and the PM records any revised assignment before resumption.

For component service writes, the harness checks [publication receipts](../../implementation-standards/architecture/contracts-and-public-surface.md#contract-publication-before-service-implementation) for the component's own contract and each consumed contract against the approved revisions and resolved artifacts. Missing, mismatched or revoked inputs block dependent implementation. A contract-only assignment grants no service writes.

Exclude test writes from all production assignments, including specialist and DevOps work. Before assigning test work, compare the Test Developer and all contributors against all production contributors, including specialist and DevOps contributors, for the behavior under test. Reject overlap even across execution IDs, role changes, generators or delegated work. Deny test changes from production assignments, including changes embedded in production files or build configuration. Reconcile actual changes and contributor history again before accepting evidence. Route test needs to the TA through the PM.

## Observe work and reconcile scope

At each consequential action, the harness checks the current activation, active assignment, execution identifier, ownership, and permitted operation. Record the work item, actor, runtime, parent where applicable, operation, target, time, outcome, and associated revision or evidence reference. Cover artifact writes, delegation, approvals, external side effects, rejected attempts, and lifecycle transitions. The harness maintains this record outside the worker's write authority.

At review submission and again before closure, compare the starting baseline with the actual candidate independently of the worker's change list. Include added, modified, deleted, renamed, and newly created untracked deliverables. Reconcile status receipts against the actual store revisions and approved transitions. Check both ends of a rename and reconcile observed external actions with their authorization. Preserve the observed changes and report any mismatch as a blocker to the PM and affected owner. Pause the affected work until its disposition is recorded and the candidate is reconciled again. For example, a Manager assignment that changes an Engine contract requires the Engine contract owner's decision and a revised assignment before that change can be accepted.

If the consuming harness cannot enforce a required decision, independently observe its effects or durably record them, suspend that capability and block the affected work. Before dispatch, activate the independent Governance Auditor and suite supervisor under [PM continuity](../infrastructure/agent-recovery.md#pm-continuity). Loss of PM oversight or evidence integrity must surface through that route even when the PM cannot send a message. Record the gap, reconcile the last trustworthy baseline with actual state, and obtain the responsible owner's disposition before resuming.

## Pause, recover, and reassign

Allow at most one active writer for each assignment and sequence concurrent modifications to the same authoritative artifact. On sleep, pause, reassignment, or recovery, invalidate the prior execution identifier before granting another writer access. Check the identifier at the point a write or decision takes effect, including queued results. Reject late writes from a superseded runtime and record the rejection. The PM reconciles in-flight actions and discrepancies before issuing a new identifier. The replacement retains the persistent agent address and contributor history. An unresolved external action stays blocked until the actual outcome is established.

## Review and close

At Ready for Review, freeze the candidate revision or content digest and the applicable input revisions. Verify each reviewer's role against the assignment. For independent review, compare the reviewer and its delegation lineage with the contributors to the reviewed work. Reject self-review, review by a contributing subagent, or review delegated back to the producing agent. A restart preserves the contributor relationship. A shared PM dispatcher may schedule independent roles.

For implementation review, the PO decides use-case and feature conformance, the SA decides System Design conformance, the owning AA decides Detailed Design and applicable implementation-standard conformance, the EA decides conformance to existing technology decisions, and the TA reviews test implementation and accepts verification evidence. Verify each approved preservation criterion independently against the frozen candidate and approved baseline. The TA records the result and evidence for each criterion and the responsible owner decides conformance in their domain. The Security Architect assesses security and privacy conformance. The DevOps Architect reviews affected delivery and operations work. Check independent audit holds before transitions. For other work use the acceptance authorities specified by its governing workflow. Record each required decision with reviewer address and runtime, role, reviewed revision, disposition, findings, and evidence reference. Route findings to the responsible owner.

The AA identifies which standards apply to the changed components. For Manager, Engine, or Access code, check handler placement and DI, Manager orchestration, Engine rule steps, Access type routing and resource ownership, contract vocabulary, and the meaning of Success when faults occur. Record findings against the affected code and a disposition for each applicable check.

Require independent [duplicate analysis](../workflows/clone-detection.md) of completed implementation packages before acceptance. The harness must also enforce the separate [increment closure checks](../workflows/clone-detection.md#increment-closure). Closing a package cannot clear linked debt. Recheck the exact integration candidate before merge and reconcile observed effects before downstream use.

Only the designated authorities accept their areas. The PM closes the work after independently reconciling scope, collecting all required approvals for the candidate, and confirming resolution of blocking findings. Prerequisite research, design, and planning items close when their own workflow acceptance criteria are met. The PM records their accepted outputs as inputs for downstream work. Implementation acceptance and final Change Set closure require verified LSI evidence for the applicable scope and revision. A rejection, missing evidence, or stale approval keeps the item open. If the candidate changes, reopen affected reviews and verification. Each still-applicable reviewer must explicitly reaffirm or replace its decision against the final candidate. Preserve prior decisions and the reason work resumed.

## Related guidance

- [Work acceptance](work-acceptance.md)
- [Logical Software Integrity](../validation/logical-software-integrity.md)
- [Authority and escalation](../authority/authority-and-escalation.md)
- [Component internal handler pattern](../../the-method/project-design/service-implementation-handlers.md)
