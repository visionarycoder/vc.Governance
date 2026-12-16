---
title: Project delivery from initialization to closure
address: governance/workflows/project-delivery
type: governance
owner: agent/ceo
status: active
version: 1.4.1
last_updated: 2026-12-15
---

# Project delivery from initialization to closure

The PM coordinates delivery decisions and verifies each prerequisite. Use the suite's existing records and Scribe receipts. The [delivery record](../../../templates/project-delivery/delivery.json) is an index into those records. A passing [structural check](../../../tools/TOOLS.md#project-delivery) alone grants no authority. Apply the [LSI gates](../validation/logical-software-integrity.md) to every affected Change Set.

For scoped work on an existing project, [register the affected baseline](framework-adoption.md#register-an-existing-project-for-scoped-work). When work uses a protected grant, apply the current runtime and delivery gates.

## Initialize the suite

Apply [framework adoption and upgrade](framework-adoption.md) to installation, intake and recovery. Use the suite ID and CEO launch revision as the restart key. Complete dependencies in order. Independent tasks in a row may run concurrently. Record the evidence listed in each row before advancing.

| Step | Authority and action | Evidence |
| --- | --- | --- |
| 1. Authorize | CEO supplies product direction, original scope, initial technology constraints, funding or resource limits, role assignments, isolated workspace and direct alert route. Specify installers, permitted actions, expiry and cleanup. | CEO launch decision and original input references |
| 2. Establish controls | Under that grant the suite operator starts the Scribe, independent auditor and supervisor from approved inputs. Use the workspace provisioned by the authorized Infrastructure Developer under the Infrastructure AA design and EA-approved technology and stores. | Workspace inventory, EA baseline, queue and store receipts, observer and recovery health |
| 3. Register | PM registers the [ownership baseline](../authority/ownership.md#suite-registry) through the Scribe, including the registry itself, protected evidence sources, review identities, PM generation, address mappings and adopted revisions. Auditor compares grants with the launch decision. | Registry revision and independent audit receipt |
| 4. Start discovery | PM opens the PO [ontology package](../../the-method/ontology.md#initial-work-package) and requirements discovery together. Preserve CEO inputs and record product handoff and priorities. | Two intake addresses and PO handoff. Dispatch after readiness |
| 5. Qualify | TA defines exercises, independent Test Developers execute [all onboarding cases](../../ONBOARDING.md#exercise-the-configured-harness), and independent observers preserve results. TA and Governance Auditor decide separately on the same frozen report. | [Qualification evidence](../validation/integration-requirements.md#qualification-evidence), both approvals and reconciliation |
| 6. Record readiness | PM checks all prior receipts, current assignments and absence of holds, retires temporary permissions and records readiness through the Scribe. | Scribe receipt for the ready decision |

Before the Scribe exists the CEO retains the signed launch decision and installer receipts outside worker control. Import and reconcile them on first registration. The temporary grant permits only installation, registration, discovery intake and isolated qualification. No application implementation, production action, self-approval or unobserved write is permitted. If a needed capability must be developed, obtain it through a separately qualified project. On failure stop at the last confirmed step, preserve observations, reconcile uncertain writes and resume by original request ID. Return expired or insufficient authority to the CEO. Apply [PM continuity](../infrastructure/agent-recovery.md#pm-continuity) on a stall.

Reconcile [specialist assignments](../authority/ownership.md#specialist-assignments) at registration and as discovery identifies new resources. The **ready** decision permits discovery and scheduling. Use the **design** check before dependent design and the **planned** check with an approved plan before implementation.

## Dispatch before implementation

The [work lifecycle](../work/work-lifecycle.md) determines the minimum gate. The protected caller resolves the work kind and checks the current PM decision. Use the same rules for manual assignments under the protected grant, automatic scheduling, retries and Scribe requests.

| Minimum evidence | Permitted work within the current grant |
| --- | --- |
| Isolated launch | Installation, registration, paired discovery intake and qualification only. No normal dispatch. |
| `ready` | Request or define work. Assign, execute, review and close `planning` work for discovery and scheduling. Require each applicable owner decision and independent review. |
| `design` | Assign, execute, review and publish System Design, Detailed Design and verification design for the approved scope after verifying its published ontology. |
| `planned` | Assign and execute contract, service, implementation, verification, operations and integration work for the approved scope. Apply additional publication, integrity and integration gates. |

The PM dispatches only registered planning requests. Bind each ID to the exact recipient, purpose and instructions under the protected grant. Reject a changed binding. An unlisted assignment cannot use readiness alone. A worker-supplied label, path or prompt cannot change a gate. Verify current authority, generation, dependencies, holds and evidence before claiming, delivering, publishing or accepting effects. Preserve the ability to block work under a hold.

Map discovery, architecture, verification design and scheduling requests to lifecycle kind `planning`. Keep routing labels separate from lifecycle kinds. The PO owns discovery and terminology. The EA, SA, AAs and assigned specialists prepare their respective decisions and designs. The TA designs verification after the same ontology prerequisite. Application test implementation requires the planned gate and an independent Test Developer. Production Developers may run existing tests under the [verification rules](verification.md). The PM sequences the work. A planning response cannot approve itself, authorize source changes or release an implementation assignment.

For `design` and every downstream gate resolve the required business domains from the independently approved scope. Verify the current standalone ontology version and digest for each domain. Resolve publication to the authenticated PO approval and Scribe publication of the same bytes. Reject draft artifacts, unsupported receipts, missing domains and stale publications. Recheck at assignment, claim, resumption and publication. At `planned` require the reviewed ontology entry addresses, revisions and digests on each outcome plan. When a publication changes, rebind current evidence and apply [LSI dependency invalidation](../validation/logical-software-integrity.md#ontology-dependencies) to affected entries and designs.

## Review requirements before committing work

The PO records each original outcome and later addition under a stable ID, application, feature and use case. Preserve original inputs and link every revision, removal or deferral to its authorized [change decision](requirement-change.md). Include reason, owner and revisit trigger for deferrals. Never delete superseded scope. The PM reconciles this inventory with CEO direction and PO-approved changes. The [scope baseline](../../../templates/project-delivery/scope.json) is obtained independently of the candidate.

For each planned increment review every row below. The named lead elicits gaps and records a disposition. Existing decision authority applies. The PO resolves business questions, the SA incorporates constraints into System Design and the TA defines independent measures and checks.

| Category ID | Lead and questions |
| --- | --- |
| behavior | PO. Which approved journeys and UAT criteria apply? Who initiates each use case, with what inputs, outcomes, exceptions and acceptance examples? |
| terminology | PO. Which published, approved ontology entries define the terms and business rules? This review is mandatory for each increment. |
| performance | SA. Which workloads, data volumes, latency percentiles and capacity limits apply? |
| resilience | SA. Which availability targets, degraded modes, recovery times and tolerable data loss apply? |
| security | Security Architect. What information, permissions, privacy constraints and review obligations apply? |
| data | PO with SA and applicable Database Architect. What invariants, retention periods, reconciliation and migration outcomes apply? |
| regulatory | PO with Security Architect. Which obligations and accountable interpretations apply? |
| accessibility | PO. Which users, interaction modes, accessibility targets and acceptance scenarios apply? |
| operations | Infrastructure AA identifies managed environments and lifecycle constraints. DevOps Architect specifies deployment, monitoring and restoration criteria. What limits apply? |
| verification | TA. Which independent observations, datasets and environments demonstrate success? |
| technology | EA. Which approved platform decisions, versions and compatibility constraints apply? |

Record **applicable** with a requirement revision, measurable criterion, test design and approval. Express quantitative criteria as workload, environment, metric, threshold, observation window and pass rule. For qualitative criteria supply an observable example and expected result. Record **notApplicable** with rationale and decision. Record **unresolved** with the question, owner, due date and affected IDs. Route it through the PM and block dependent work. Never infer a missing target. Limit an increment baseline to the selected outcomes and dependencies so unrelated approved work can proceed. Reconcile every increment with the full inventory at closure.

## Plan and prove integration

Before implementation the SA specifies interactions in System Design and obtains independent approval. The PM sequences them in the project network. The TA owns scenarios and expected results under the [verification workflow](verification.md). AAs supply published contract references as each becomes available. The **planned** check requires the review above and a plan for every selected active outcome. Contract development may start before publication. Apply the [publication gate](../../implementation-standards/architecture/contracts-and-public-surface.md#contract-publication-before-service-implementation) separately before dependent implementation.

1. Trace each use case to its requirements, ordered interactions, components, contract versions, external dependencies, environment, test data and cleanup. Respect VBD call rules. Identify the earliest feasible complete business use case. Schedule it first or record the dependency, owner and earliest feasible milestone. Exercise a real entry point through the participating components to an observable result.
2. Plan success, failure and recovery checks with expected effects, including persisted state. Record temporary substitutes, their owner and removal condition. The Infrastructure Developer provisions the approved environment. DevOps binds the accepted target to the pipeline. The TA decides test suitability. Independent Test Developers execute against the frozen candidate and actual provider and consumer revisions. Record the published contracts, participating builds, observed results, run receipts and TA decision. Retire substitutes from the acceptance path.
3. Require **integrated** before accepting the affected feature or promoting the release. Reconcile planned and observed versions, evidence and approvals. A substitute, skipped check, missing dependency or failed scenario leaves the interaction open. Route discrepancies by cause through verification. Change to a protected dependency invalidates affected results and downstream decisions. Reassign, rerun and reapprove before resuming.

## Reconcile and close

| Level | Evidence required before PM closure |
| --- | --- |
| Feature | PO records each required journey and UAT decision against the approved use case and actual candidate. Require acceptance of every required outcome. TA accepts independent end-to-end evidence. SA checks conformance. Link verified Change Sets and actual candidate revisions. |
| Application | Reconcile all included features, cross-application interactions and applicable quality criteria. Obtain PO, SA and TA acceptance and the [release decisions](release.md) for each deployed application. Record health, recovery, documentation and support owner acceptance. |
| Project | Use the complete original inventory plus approved changes across every increment. Compare required and delivered IDs in both directions, including absent applications, extra behavior, removals and deferrals. Resolve discrepancies through change control. Confirm handoff of support, runbooks, outstanding obligations, residual risks and retained evidence. |

The **closed** check uses the independently retrieved full project baseline. A partial increment cannot establish project completion. For intentionally excluded scope retain the original entry and authorized disposition. A deferral is never a delivered feature. An entirely cancelled project needs a CEO cancellation decision and separate archival record. Reject stale evidence, unresolved obligations, unsupported exclusions, unaccepted handoffs and blocking audit findings. The Governance Auditor independently checks reconciliation. The PM records closure through the Scribe only after all applicable owners accept. Preserve the decisions and revoke outstanding temporary assignments. Reopen affected decisions if protected inputs change. Route later production feedback through [incident and change handling](production-feedback.md).
