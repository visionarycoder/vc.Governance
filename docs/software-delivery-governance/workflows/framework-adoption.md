---
title: Framework adoption and upgrade
address: governance/workflows/framework-adoption
type: governance
owner: agent/ceo
status: active
version: 1.4.0
last_updated: 2026-12-29
---

# Framework adoption and upgrade

Use the [six initialization steps](project-delivery.md#initialize-the-suite) when establishing a protected runtime. For the next change to an existing project, [register the current baseline for scoped work](#register-an-existing-project-for-scoped-work). Framework commands produce candidate files and observations. The protected caller resolves the [delivery evidence](../../../tools/TOOLS.md#project-delivery) from independent sources before each transition. A command exit code, a Git merge or a generated document cannot authorize work.

## Select how to use Governance

| Use | Required inputs and evidence | Authority |
| --- | --- | --- |
| Guidance in an existing delivery process | Use the current work item, approved outcome, responsible owners, and scoped baseline. Keep review and verification in the project's existing records. | The project's current owners make decisions and authorize effects. |
| Standalone verification in existing CI | Supply only the records for the selected validator mode. For a scoped change, link the exact base and candidate revisions, applicable ontology and contracts, approved scope, preserved behavior, and independent verification. | The check reports a result for the supplied evidence. The project's owners decide acceptance. |
| Protected delivery | Establish or reuse the current protected grant, approved revisions, independent observation, and qualification. Apply the readiness gate for each assignment and effect. | The protected runtime checks the current grant and evidence before it permits an effect. |

For a standalone role-skill check, copy the work-item citation and the adopted `role-skill-map.json` into a CI working directory. Install the [Governance Validator](../../../tools/TOOLS.md#install-the-validator-tool) and run:

```text
dotnet tool run vc-governance-validator -- --capability work-item.json --map role-skill-map.json
```

Exit code 0 confirms that the cited skills are allowed. Exit code 1 reports a failed check. Exit code 2 reports an invalid invocation. For independent integrity evidence, use [the integrity check](../../../tools/TOOLS.md#run-the-installed-validator). Use the delivery modes when the project has the scope, delivery, and authorization evidence for that mode.

For protected delivery, adopt the [duplicate prevention policy](clone-detection.md#mandatory-prevention) with the corresponding code reuse contracts and independently qualified controls. A guidance review or standalone validator result cannot certify write enforcement. During upgrades, suspend affected implementation until the [full qualification](../../ONBOARDING.md#exercise-the-configured-harness) passes. Preserve historical evidence and reconcile existing work before issuing new leases.

## Consuming upstream Ifx

When the EA approves upstream Ifx consumption, record whether the suite uses a package or a source project and how it verifies the selected artifact. For packages, record identity, version, digest, and trusted evidence tying that artifact to the approved source commit. For source references, verify the checkout and the source files used by the build match the adopted pin. Preserve the upstream identity and provenance. Do not use copied source as an untracked substitute for the approved dependency. List suite-local additions and their owning capability in Detailed Design or Surface Area. Resolve ambiguous references by identifying the exact defining project or package and approved revision.

## Register an existing project for scoped work

Use the current work tracker, repository, review process, and CI records for an existing project's next approved change. The authorized project lead may use role modules as guidance in its human-led delivery process. Work already subject to a protected grant continues through that grant, including manual assignments. Protected dispatch, protected writes, and Framework readiness decisions require the adopted qualified runtime and [delivery gates](project-delivery.md#dispatch-before-implementation). Reuse a current launch and qualification when their bindings still apply. To establish a protected runtime, follow [Prepare and register](#prepare-and-register).

1. Record the work item, exact repository revision, approved outcome, accountable owners, permitted scope, and affected components and contracts. Link the current requirements, design, and decisions by stable reference and exact revision. Record observable behavior to preserve, verification criteria, and known failures from applicable baseline checks.
2. Distinguish observed behavior from approved intent. Route disputed outcomes and missing domain terms to the PO. Obtain the approved standalone [ontology](../../the-method/ontology.md) for each affected business domain before dependent design or development. Route missing or conflicting design decisions to the responsible architect. Hold dependent work until the accountable owner resolves the gap.
3. For a contained change, apply the required independent review and verification against the accepted design and contracts. When a change affects a boundary or public contract, obtain the required design approval, identify affected consumers, and verify compatibility and contract publication before dependent implementation. For data or deployment changes, apply the applicable migration, recovery, and release procedures.
4. Record the exact accepted candidate, independent verification and preservation results, and the responsible owners' decisions. Recheck affected evidence if an input changes. Start the next assignment from the accepted revision and reuse evidence whose scope and revision bindings still apply.

## Prepare and register

1. The CEO identifies the suite and launch revision, grants bounded installation authority and retains the original direction. Verify the distribution against a trusted release. Resolve instructions, tools and templates at the exact revisions in `framework-lock.json`, even when a navigation link points to another revision. These source pins are separate from the [EA package policy](../roles/enterprise-architect.md). Record whether the suite consumes upstream Ifx. When upstream use is approved, record the consumption mode and resolved dependency. Record any local IFX additions under the suite-local IFX AA and the [IFX scope rules](../../implementation-standards/architecture/architecture-and-vbd-boundaries.md#ifx-scope). Route upstream changes through the normal upstream ownership process.
2. In the authorized isolated workspace use `vc framework init --suite PATH --name ExampleSuite` with the actual suite name. Stage drafts only. Preserve existing content, including requirements. Keep a manifest of paths, before and after digests, the request ID, actor and release. A repeated request may complete missing outputs after verification. A different suite ID, conflicting file or uncertain write requires reconciliation before replacement. Keep installation evidence outside worker control until registration.
3. Check `framework.json` against the launch identity and run `vc framework validate`. Provision the [protected runtime](../infrastructure/durable-context-and-rehydration.md#agent-runtime-directory) separately. A checkout cannot create a second authority. Exclude private state from Git. The authorized operator establishes the Scribe, independent auditor and supervisor. The PM registers the approved mapping, including `docs/plan/status.md`. Route all governed Markdown writes through the Scribe. Reconcile staged files and receipts before use.
4. The PM opens distinct PO ontology and requirements discovery work items. Register their source references and handoff before readiness. Dispatch only after readiness. Run the complete [qualification table](../../ONBOARDING.md#exercise-the-configured-harness) against the deployed configuration. Retain independent observations, both decisions on the same frozen report and reconciliation. Retire temporary grants.

Use the existing [delivery record](../../../templates/project-delivery/delivery.json). Each row names the corresponding fields under `startup`. Attach evidence to the referenced records.

| Initialization evidence | Receipt fields |
| --- | --- |
| Signed authority, workspace inventory, installation and validation output, configuration and lock digests | `launch`, `workspace`, `technology` |
| Runtime identity, storage, health, grants, directory and observation routes | `scribe`, `auditor`, `supervisor`, `registry`, `grantsAudit` |
| Separate work items, original inventory and ownership transfer | `ontology`, `discovery`, `handoff` |
| Frozen report, distinct TA and Governance Auditor decisions, recovered requests and retired permissions | `qualification`, `taApproval`, `auditApproval`, `reconciliation` |
| PM decision after all preceding evidence is current and blocking holds are clear | `ready` |

## Operate the authorized launch

Provision identities, role bindings, planning requests and document grants from the protected launch inventory. Reconcile repeated provisioning against that inventory. Preserve assignment history and credentials. Register any local alias, such as `agent/auditor` for `agent/governance-auditor`, against one canonical identity. Keep supervisor, auditor and PM credentials separate.

Apply [dispatch before implementation](project-delivery.md#dispatch-before-implementation). A grant for planning documents identifies the exact owner and Markdown destination. Only the Scribe publishes after validating the expected revision and current authority. Reject redirected paths and attempts to write outside the grant. Recheck work kind and the approved ontology prerequisite independently when recording design journal transitions.

Schedule eligible work within approved capacity. Supervise independently of PM dispatch. Record stalled or uncertain work and reconcile before retry. A scheduler cannot attest to another actor's liveness. Route escalations to the accountable authority and retain the request, actor, decision, scope and revision. Operator responses cannot replace protected grants, independent approvals or gate evidence.

Qualify the exact installed release and configuration. Bind the installation record to the source revision, component lock and verified package digest. Synthetic exercises check compatibility only. Require independent observations of each adopted case on the deployed harness in an isolated environment before recording readiness.

## Intake before and after handoff

Treat `docs/business/intake.json` as a discovery index. Reconcile it against the original CEO inventory, including external inputs. Preserve the source, actor, date, revision and exact bytes or a protected immutable reference with its digest. Do not put confidential inputs in public Git. Record changed content as a linked new revision. Retrying an unchanged input must not open duplicate work.

| Classification | Required evidence |
| --- | --- |
| Original input | Preserve the stakeholder's words and provenance separately from interpretations. |
| Proposed requirement | Link the draft to its source. Identify assumptions, including those in an existing document. Flag component placement, sharing, dependencies and other proposed design choices for accountable review. |
| Approved requirement | The PO records a decision against a specific revision after handoff. The EA resolves technology choices under the CEO direction. |
| Baselined requirement | The PM reconciles the independently approved [scope](../../../templates/project-delivery/scope.json) against original inputs and decisions. Bind the exact scope bytes to the delivery record. |
| Superseded requirement | Preserve the prior revision, successor and [change decision](requirement-change.md). Invalidate dependent work. |

At intake preserve each proposed architecture directive and the product outcome it was meant to support. The PM routes design choices to the SA, technology constraints to the EA, and product or ontology decisions to the PO after handoff. Record the disposition under [requirements analysis](../../the-method/system-design/requirements-analysis.md) and hold the affected design or work while a material conflict remains unresolved.

For example, a requirements document may quote a request for exportable order history and propose a CSV format. Preserve the quote and draft separately. Only the PO can accept the proposed behavior through the normal process. Record removals and deferrals under the existing outcome dispositions. The `ready` gate permits discovery and scheduling. The `design` check verifies the published PO ontology before dependent design work. The `planned` gate precedes implementation, `integrated` precedes feature acceptance or promotion and `closed` reconciles full scope.

## Upgrade and recover

1. The EA reviews compatibility and technology impact. Obtain CEO authority for changes to grants, host authority or reserved decisions. Record the current and candidate release, exact locks, migration plan, affected dependencies, fallback and approval. Reject an incompatible candidate before changing the active baseline.
2. The PM pauses affected dispatch. Reconcile pending writes and publication effects. Record a recovery point with the prior lock, schema, event position and artifact digests. Test the candidate in isolation, including framework smoke checks. Applying a candidate lock does not activate the new runtime.
3. Preserve the suite ID and original launch reference unless the CEO issues a new launch. Revoke obsolete writers before switching authority. Invalidate dependent checkpoints and evidence under [logical software integrity](../validation/logical-software-integrity.md). Requalify a changed baseline against the full adopted table and repeat readiness before dispatch. Recheck affected plans and downstream gates before relying on them.
4. On interruption keep dispatch paused. Compare receipts, stored digests and pending effects with the last confirmed step. Resume the same request or restore the approved compatible baseline under the recovery plan. Never replay a confirmed effect or roll an older binary onto incompatible state. Escalate unresolved divergence through the [recovery policy](../infrastructure/agent-recovery.md#recovery-policy).

## Authorized development reset

A request to restart development starts a scoped change under the existing launch unless the CEO explicitly issues a new launch. The PM pauses affected work, reconciles pending effects and records the owner, exact baseline, affected designs, source and tests, proposed dispositions and recovery point. Preserve original intake, approved requirements and ontology, decisions, grant history, journal and receipts. Preserve the prior code and design revisions in the recovery record.

Before removing or replacing artifacts, the PM resolves each owner through the [ownership registry](../authority/ownership.md#suite-registry) and records the applicable approvals against the exact reset plan, scope and artifact revisions. Obtain explicit removal or replacement approval from the responsible AA for application code and the TA for test assets, along with applicable SA conformance review and CEO decisions on reserved scope or changes to authority.

Revoke affected executions and invalidate their dependent approvals, checkpoints and verification evidence. Carry out the reset through assigned work under the existing gates for its scope. Reapprove affected designs and plans and verify publication prerequisites before issuing fresh dependent assignments. If the reset changes the qualified baseline, invalidate its readiness, run the [complete qualification](../validation/integration-requirements.md#qualification-evidence) against the changed baseline and record fresh readiness before dispatching work against it.

## Authorized dis-adoption

Dis-adoption ends framework consumption for a suite. It requires explicit CEO direction and is the lifecycle counterpart to initialization: the scaffold is removed, the suite and its evidence remain. The PM pauses affected dispatch, reconciles pending writes and publication effects, and confirms the deployment host is stopped with no in-flight assignments before any removal.

1. Record an authorized dis-adoption decision outside the suite that binds the suite identity, the exact framework revision that will execute the removal and a decision reference. The framework tool verifies the binding and refuses a missing, internal or mismatched decision. A forced override of the host-state check requires a recorded operator decision.
2. Execute the removal with the framework uninstall command and the recorded decision file. The command archives every removed byte set with its digests and the decision reference under `docs/plan/uninstall/<revision>` before deleting anything. Reconcile a conflicting archive before continuing; never overwrite recorded history.
3. Preserve all suite-owned content and delivery evidence: source, tests, requirements, the intake index, designs, architecture decisions, grants history, journal, receipts and prior archives. Evidence outlives the scaffold.

After dis-adoption the suite is uninitialized. A later initialization stages a fresh scaffold, and the normal [qualification](../validation/integration-requirements.md#qualification-evidence) and readiness gates apply before dispatch. Resolve disputed retention of runtime state through the [recovery policy](../infrastructure/agent-recovery.md#recovery-policy).
