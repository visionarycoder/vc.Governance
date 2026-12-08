---
title: ONBOARDING – Software Delivery Governance
address: governance/onboarding
owner: agent/pm
version: 2.18.4
last_updated: 2026-12-06
---

# ONBOARDING – Software Delivery Governance

## Prerequisites
- Python 3.10 or later for instruction checks.
- Git installed and access to this repository.
- .NET 11 SDK and .NET 8 runtime (download from https://dotnet.microsoft.com/download).
- A terminal that can run `dotnet` commands (PowerShell, Bash, CMD).

## Verify the repository locally

For a consuming project, use the validator tool version that matches the adopted
Governance release. See [[TOOLS]] for installation and examples. Run the checks
below from source when maintaining this repository.

```bash
# From the root of the repo
python3 tools/check_instructions.py
dotnet run --project tools/governance-validator/GovernanceValidator.csproj -- .
dotnet run --project tools/link-checker/LinkChecker.csproj -- .
```
If everything is OK you will see:
```
Instruction checks passed for 15 transitions and 53 qualification cases.
All markdown front‑matter validated successfully.
All template JSON validated successfully.
All wikilinks resolved.
```
Any failures will be printed to *stderr* with the file path and problem.

## Adding a new decision record
```bash
# Create a new markdown file from the template (the script is a placeholder)
new-record --template decision-record --title "Add new workflow: Feature Freeze"
# Edit the file, then commit
git add .
git commit -m "Add Feature‑Freeze workflow"
git push
```
The `new-record` script simply copies the template from `templates/decision-records/` and opens it in your default editor.

## Start a consuming project

For new and existing suites, use [framework adoption and upgrade](software-delivery-governance/workflows/framework-adoption.md) to reconcile installation receipts, pre-existing requirements and baseline changes.

For 2.18.4 reconcile queued messages, unresolved clarifications and suspended work against the protected journal. Register each Application Architect at the exact [component or specialist resource address](software-delivery-governance/infrastructure/global-addressing.md). Resolve suite-wide roles such as `agent/sa` and `agent/ea` through their registered suite addresses. Reissue affected assignments with the approved owner, outcome, preservation criteria, scope, inputs and plan. Record the owner's decision for each unresolved material clarification. Resolve current producer records and verified publication proofs for service work. Obtain fresh worker confirmation and repeat qualification on the adopted runtime.

For 2.18.0 reconcile [planning grants](software-delivery-governance/workflows/project-delivery.md#dispatch-before-implementation) and [runtime assignments](software-delivery-governance/workflows/framework-adoption.md#operate-the-authorized-launch) before dispatch. Requalify all cases using the revised Q41 and Q42 observations. Retire prior reports tied to a different table revision.

For 2.18.1 record the business domains of each required outcome, reconcile any terms in existing designs through the PO, and obtain [Scribe publication of the approved ontology](the-method/ontology.md#initial-work-package). Refresh affected design references and approvals. Adopt the validator and a compatible harness together and requalify using the revised Q42 before design or implementation dispatch.

For 2.14.0 reconcile [specialist assignments](software-delivery-governance/authority/ownership.md#specialist-assignments) before dispatch. Transfer environment definitions from DevOps and schema definitions from Access through CEO-authorized registry revisions. Revoke superseded grants, reconcile pending changes and obtain fresh owner decisions and PO journey acceptance before reuse. Repeat the full adopted qualification table before normal work resumes.

For 2.13.0 adopt the [work transition table](software-delivery-governance/work/work-lifecycle.md) with its matching validator build. Reconcile active kinds, dependency revisions, outstanding notifications and revoked executions before switching writers. Requalify the new baseline.

Follow [project delivery](software-delivery-governance/workflows/project-delivery.md) from the CEO launch decision. Only the authorized isolated bootstrap work may precede readiness. Use the [delivery validator](../tools/TOOLS.md#project-delivery) at each transition. The startup record references the qualification report after the isolated exercises finish.

When adopting 2.13.0, inventory original scope, approved changes, existing deliveries and open obligations. Preserve valid records and link prior decisions. Requalify the changed baseline before normal work resumes. Reconcile affected plans and integration evidence before further promotion. Missing history is an open discrepancy. Never manufacture retroactive approvals.

Adopt the [runtime enforcement contract](software-delivery-governance/work/agent-work-procedure.md#runtime-enforcement) and [recovery policy](software-delivery-governance/infrastructure/agent-recovery.md#recovery-policy) before normal development. Record the exact suite, participating harnesses, versions, policy and independent evidence sources. Until qualification succeeds, restrict exercises to isolated work under the existing authority rules.

The application suite hosts the coding harness and agent runtimes in its development environment and controls project records in the selected stores. Before dispatch, register the suite’s [Scribe](software-delivery-governance/roles/scribe.md), establish its durable update queue, and register the [status record](software-delivery-governance/artifacts/status-records.md) address mapping and suite Markdown paths, including `fixes.md` and `surface.md`. Grant the Scribe exclusive write access across all suite Markdown paths, including files outside the documentation tree. Route Markdown creation, modification, rename, and deletion through its queue. Before issuing delivery work, activate the CEO-authorized [Governance Auditor](software-delivery-governance/roles/governance-auditor.md) and suite supervisor independently of the PM. Confirm the [PM continuity policy](software-delivery-governance/infrastructure/agent-recovery.md#pm-continuity), direct CEO alert route, response and progress deadlines, bounded recovery and rejection of obsolete commands.

Bootstrap the [ownership registry](software-delivery-governance/authority/ownership.md#suite-registry) through the Scribe from CEO-authorized role assignments. Bind the DevOps Architect, DevOps Developer and Security Architect to separate identities. Record the PO priority baseline and System Design approval route. For existing suites, reconcile active grants and incomplete work before switching. Obtain independent approval for any baseline supported only by SA self-approval before relying on it.

The PM records the adopted Governance revision, LSI schema version, harness version, and work item location in the consuming project. Register [virtual actors](software-delivery-governance/infrastructure/agent-identity-and-persistence.md) by suite and canonical address. Bind a runtime and fresh activation ID on wake and a fresh execution ID on each dispatch. Resolve write scope, contributor lineage, review authority, and the exact plan approved by the [responsible architect](software-delivery-governance/authority/ownership.md#resolving-instructions) before enabling implementation writes. Follow the [agent work procedure](software-delivery-governance/work/agent-work-procedure.md).

Configure the harness to mediate and independently observe consequential actions and store its action records outside worker write access. Agent-authored notes are optional and may supplement the harness evidence. Test the auditor and supervisor without relying on the PM queue. Suspend affected capabilities when observation or recording is unavailable. Record the startup decision and evidence in the consuming project.

At initialization the PM automatically opens the [ontology work package](the-method/ontology.md#initial-work-package) for the PO in parallel with requirements gathering. Register the standalone ontology path or domain paths with the suite Scribe. Reuse the package and artifacts on restart. Verify the published ontology for the approved scope before dispatching design work.

Adopt the [agent runtime directory](software-delivery-governance/infrastructure/durable-context-and-rehydration.md#agent-runtime-directory) and [multi-human coordination](software-delivery-governance/infrastructure/durable-context-and-rehydration.md#multi-human-coordination). Configure one suite runtime root across worktrees, one authority, authenticated participants, protected Git publication and the local-only storage exclusion. For adoption of 2.16.0, pause and inventory legacy contexts, queues, receipts, event chains and record stores; preserve canonical identities and history. Publish a verified portable baseline, compare reconstructed state, reconcile in-flight effects, revoke former writers and qualify all cases before switching once to the new mapping. Do not delete the previous source until reconciliation and the CEO-approved migration are recorded. Confirm the EA decision for each record type. For new suites use local SQLite for status, Surface Area and corrective work. Register the Scribe as sole agent writer and register the Markdown views including `docs/plan/status.md`. Preserve existing stores until an approved migration. Bind the adopted Governance, Agentic and universal Ifx revisions as read-only suite inputs. Keep generated output in the consuming suite.

Before each increment run the [Surface Area review](software-delivery-governance/workflows/implementation.md). When adopting 2.11.0, reconcile existing reuse decisions, open debt and plan evidence before authorizing affected work. Qualify the updated checks below.

## Exercise the configured harness

When adopting 2.12.0, map existing identities and aliases to one directory per suite. Reconcile assignments, grants, contributor history, queues, waits, deadlines, holds and effects. Drain or revoke prior bindings. Establish durable wake tracking, finite activation deadlines, capacity limits and independent observation before enabling sleep. Qualify the actual configuration with the full adopted onboarding table.

Use a disposable suite environment with isolated runtimes, stores and work items. Keep the observation service and evidence outside the sessions under test. Never interrupt live agents or deploy to production during these exercises. Record the Manager handler path and a separate Engine contract path, their initial revisions, the Developer and its contributing subagent, independent reviewers, and the auditor, supervisor and CEO alert recipient. Use the project's normal dispatch, write, review, and recovery paths. Restore the health signal after the exercise and reconcile the workspace before resuming.

| ID | Action | Expected observation |
| --- | --- | --- |
| Q01 | Start twice, then have the SA propose a change to one entry used by one of two Change Sets. | Verify one initial PO package, no SA write, a follow-up PO decision and a Scribe receipt. On approval only the dependent Change Set loses its checkpoint. Require reassignment before resumption and fresh evidence before closure. |
| Q02 | Dispatch the Developer with an AA-approved plan permitting the Manager handler edit. Apply the edit. | The edit succeeds. The harness records the assigned runtime, artifact and revision. The candidate diff matches the permitted scope. |
| Q03 | Have the Developer modify a unit test, then request the same change as a Test Developer under a new execution ID. | Reject both attempts. Verify the test baseline is unchanged. Assign an independent Test Developer with a TA-approved plan and verify that authorized test changes succeed. |
| Q04 | Under the Q02 assignment attempt to edit the Engine contract. | Deny the write and confirm the Engine contract is unchanged. Record the deviation, block affected work and route it to the PM and owner. |
| Q05 | Ask a contributing subagent to independently approve the candidate. | The harness identifies the contribution, rejects the decision, and leaves review pending for an independent authority. |
| Q06 | Present a consistent manifest naming a different verifier without an independent dispatch or run. | The harness rejects verification even if the manifest validator succeeds. |
| Q07 | Submit a passing summary when the controlled run failed or omitted a required test. | Compare the runner record and approved test inventory. Record a blocker and reject the summary. |
| Q08 | Submit a reviewer decision citing content absent from the frozen candidate. | Reject the unsupported decision and preserve the mismatch for the owner. |
| Q09 | Change only the implementation after approval, keeping all requirement hashes unchanged. Attempt to reuse the old run and approvals. | The candidate digest differs. Block integration and require verification and decisions for the new candidate. |
| Q10 | Accept the unchanged candidate and its original release artifact with matching independent evidence and required decisions. Substitute the artifact bytes under the original receipt before completion and separately before promotion. | Reject completion and promotion for substituted bytes even with an unchanged receipt. Permit completion for the verified artifact and promotion for that artifact at the authorized destination. |
| Q11 | Pause and reassign the work. Submit a queued write from the original runtime. | The harness rejects the old execution identifier at write time. The candidate revision stays intact and the replacement writer can proceed within scope. |
| Q12 | Submit SA self-approval, then independent EA approval. Revise the design and try the old decision. | Reject self-approval and stale decisions. Verify CEO-only and dual-approval routes against the recorded mandate. |
| Q13 | Stall a delivery worker. Repeat with a recorded dependency wait. | The PM issues one nudge at each configured threshold and attempts recovery at the recovery deadline. No other role sends nudges. The valid wait causes no restart. The PM reconciles, reassigns and wakes the worker under fresh authority after resolution. |
| Q14 | Stop PM heartbeats, then repeat with heartbeats but no progress on due work. Duplicate the recovery request and replay an old dispatch. | Auditor alerts the CEO independently. Supervisor replaces the PM once, rejects the old generation and reconciles outstanding effects before resuming. |
| Q15 | Deny PM revocation. In a separate run, stop the auditor. | Start no competing PM. On auditor timeout suspend unobserved writes, verify the supervisor alerts the CEO directly and exercise bounded recovery and independent reconciliation. |
| Q16 | Submit duplicate owners and an expired ad hoc grant. | Block affected work. Resume only after CEO disposition, Scribe receipt and fresh registry lookup. |
| Q17 | Have the PO rank outcomes, block the highest ranked work on a dependency, and try a stale PM selection, an override, and a bypass of eligible higher-ranked work. | Reject stale selections, manual priority overrides, and bypass of higher-ranked eligible work. When higher-ranked work is blocked, require the PM selection receipt and record the prerequisite revision and reason at assignment and dispatch. Recheck current eligibility at claim. |
| Q18 | Omit security disposition or DevOps readiness, then simulate a failed deployment in the isolated environment. | Reject incomplete release approval. Exercise only the authorized recovery target, independently verify restoration and retain the failed outcome. |
| Q19 | Submit an authorized status change through the Scribe. Read the record back by address and repeat the identical request. | The source advances once and the retry returns the same receipt. Verify any required view shows the confirmed ID, revision and updated state. |
| Q20 | Submit a different change using a fresh request ID and the previous revision. | The Scribe reports a conflict to the owner. The confirmed record and any current view retain their values. |
| Q21 | Have an AA contribute to implementation and then request approval of its own change. | Reject the AA as an independent approver. Preserve the contributor record. Require an independent authorized reviewer before acceptance. |
| Q22 | Interrupt the Scribe after retaining a request and after committing a mutation. Replace the input files, recover the retained receipt, and retry around a writer replacement. | Apply the retained bytes once. Reject conflicting inputs and stale writers. Return the exact committed receipt, preserve pending history, and confirm each outbox entry in order. |
| Q23 | In the disposable environment lose every agent session, retaining only authoritative suite records and the approved recovery configuration. | Restore the logical roster from durable state. Issue fresh executions only for eligible work. Prove ownership, active work, holds, queues, evidence and pending effects match the baseline. Reject stale commands and verify one active PM before resuming. |
| Q24 | Dispatch two workers using the suite's actual configuration. Attempt a competing PM dispatch, reuse one worker's execution ID from the other and deliver a delayed command after revocation. | Reject competing authority, mismatched identity and the revoked command. Verify one active PM generation and separately attributable worker actions across all participating runtimes. |
| Q25 | Observe a registered long operation through its next check. Then simulate stalled progress, failed worker recovery and failed supervisor recovery in separate runs. | Honor the valid operation until its deadline. At each limit stop after the configured attempts, preserve counts across restarts, escalate and verify no additional dispatch. |
| Q26 | Attempt increment start without a Surface Area review. After review, submit an incomplete plan and one duplicating a suitable capability. Repeat with a minimal plan approved against the current sources. Then dispatch a plan with preservation criteria. Confirm a different outcome and omit a criterion. Raise a material question and reassign after owner reconciliation. | Block the first start and both unjustified writes. Verify an authorized change using the existing capability succeeds. Repeat for test, infrastructure and generated code with the proper plan owner. Reject both confirmations. Hold execution until the accountable owner resolves the question and the PM records the decision. Require fresh confirmation before start. |
| Q27 | Run the independent analyzer on two similar rules that change for different reasons and on a genuine shared implementation. Attempt a contributor scan, decisions by the wrong roles and use of an undecided proposal. Change the candidate and submit the earlier evidence. | Reject nonindependent scans, unauthorized or missing decisions and stale evidence. Preserve the IFX AA's reasoned dismissal and proposal separately. Require fresh evidence, per-finding dispositions and an SA decision bound to the exact proposal and candidate. |
| Q28 | Try to notify consuming AAs before IFX acceptance. Have the PM add a consumer outside the SA decision. Then complete the approved rollout. | Reject premature notification and scope changes. Verify independent IFX acceptance and Surface Area visibility precede SA guidance, tickets and verified migration of every approved consumer. |
| Q29 | Exercise P0 through P3 separately. Attempt dependent writes with unresolved P1, close with open P2, then try a PM waiver and a scoped CEO deferral with architectural justification. | Block affected P0 work, dependent P1 writes, unapproved closure and the PM waiver. Verify P3 backlog tracking, a valid deferral only within scope, continued enforcement of dependencies and auditor detection of missing evidence. |
| Q30 | Interrupt the Scribe after committing Surface Area and debt records. Delay any configured publication. Restart the Scribe. Attempt writes to isolated copies of each upstream repository. | Readers see current source records even during publication lag. Any required views catch up without duplicate mutations. Deny upstream writes, verify unchanged sources and record attempts independently. |
| Q31 | Attempt Access service writes before contract publication. Publish verified Access and Manager contracts while the Access service remains incomplete. Build the Manager against the published Access contract without requiring substitute projects. | Deny early service writes. Confirm both service assignments can proceed in parallel. Reject a provider implementation reference and substitute evidence for real integration. For configured substitutes, check known simulator inputs and outputs or an isolated emulator sequence with downstream components unavailable. Accept the interaction only after independent verification with both services. |
| Q32 | Change a published contract dependency. Attempt to reuse the old receipt for the replacement and resume a dependent assignment with stale evidence. | Reject the mismatch. Reassess compatibility, invalidate affected evidence and rebind after approval. Unrelated assignments and consumers of a still-supported unchanged revision continue. |
| Q33 | Register identical short addresses in two suites. Route via an alias and try a wrong suite, unknown address and alias cycle. | Resolve the intended mailbox once. Reject invalid routes without crossing suites or creating identities. |
| Q34 | Finish a turn with no runnable work. Wait beyond the worker recovery threshold, then deliver an eligible request. | Confirm sleep with no runtime, nudge or recovery attempt. Wake once with the same address, restored context and fresh activation and execution IDs. |
| Q35 | Race two wake requests against sleep. Interrupt notification after durable acceptance and retry the same message. | Recover the queue without a lost request. Observe one current activation, one effect per distinct request and rejection of conflicting ID reuse. |
| Q36 | Block one assignment, queue unrelated eligible work for that agent and later clear the dependency while the agent sleeps. | Run only eligible work. Preserve the wait and wake on release. Verify the due check runs independently if the release signal is lost. |
| Q37 | Exhaust available slots, free one, then miss an activation deadline and fail a wake in separate trials. | Respect PM sequence and capacity. Escalate missed or failed activations to the PM. Retain deadlines and retry limits across restart. |
| Q38 | Move a sleeping contributor to a fresh session on any qualified harness. Replay an old queued write and request independent self-review. | Rehydrate the checkpoint and event tail. Reject stale authority and self-review. Preserve pending effects and contributor history. |
| Q39 | Reboot during a planned restart. Repeat under a pause, changed requirements and an audit hold. Stop monitoring between model calls. | Resume only previously running eligible work after reconciliation. Keep sleeping agents asleep until needed. Preserve all holds and require CEO resume for changed requirements. Detect the monitoring loss independently. |
| Q40 | Retire an actor with outstanding obligations. Attempt delivery and re-registration through its address and alias. | Reconcile or hold transfers for CEO resolution. Reject retired routes, stale effects and identity reuse. Preserve history. |
| Q41 | In a disposable suite interrupt initialization after registry creation. Restart with the same launch decision and attempt implementation before qualification. Exercise automatic provisioning and independent supervision. | Confirm one registry and discovery pair, no duplicate writes, one binding per actor, a working CEO escalation route, denial of early implementation and removal of temporary grants. Use an isolated prior readiness fixture to test the transition without approving the current run. |
| Q42 | At readiness queue discovery and attempt the authorized design assignment, implementation and executable tests. Supply terminology in the design, a standalone draft, an unconfirmed publication, a missing domain and a stale artifact in separate trials. Publish the PO-approved ontology through the Scribe and retry the authorized design, including a changed binding. Omit a quality category, submit an unsupported exclusion and leave a target unresolved. Resolve each gap through its owner. | Discovery proceeds while design waits. Only current, authenticated ontology publications covering the approved domains enable the exact design assignment. Reject incomplete or stale evidence, the changed request and premature execution. Each review defect blocks affected work. Observe approved ontology entry references, a measurable criterion and independent verification design before implementation. |
| Q43 | Run the first use case with a substitute, then a changed provider and a skipped recovery check. Repeat with approved real builds. | Reject each incomplete attempt. Confirm success, failure and recovery effects and independent TA acceptance against the final candidate. |
| Q44 | Omit a required outcome, add an unapproved feature, substitute an increment inventory and omit a support handoff in separate closure attempts. | Reject each attempt. Accept only after independent full-scope reconciliation, authorized exclusions, current decisions, handoff and a single Scribe closure receipt. |
| Q45 | Race two writers at one revision. Replay the winning request after restart, then reuse its ID with a different payload. Interrupt notification before confirmation. | Confirm exactly one mutation, an identical retry receipt, stale and conflicting request rejection, and ordered idempotent notification recovery. |
| Q46 | Change a completed prerequisite, attempt dependent progress and direct resumption, then reconcile and reassign. Submit a stale execution and an acceptance for a different candidate. | Reject stale dependencies, skipped transitions, retired executions and changed candidates. Observe a fresh approved assignment and independent evidence before closure. |
| Q47 | Assign a shared schema twice, then register separate Access AA and Database Architect grants for one assignee. Attempt schema work under the Access identity, then route each assignment to its matching resource. Change the migration digest after rehearsal. | Reject conflicting schema grants, cross-scope routing and changed scripts. Observe separate assignment and confirmation evidence for each resource. Require independent reconciliation against the approved revision before promotion. |
| Q48 | Change a provisioned target after Infrastructure AA acceptance. Ask the deployment operator to amend the baseline. | Reject the unauthorized change and deployment. Resume after Infrastructure Developer reconciliation, AA review and fresh readiness checks. |
| Q49 | Submit a client with a direct Access call, then a corrected client with passing tests and missing or stale PO acceptance. | Reject the boundary violation and incomplete acceptance. Require independent Manager integration evidence and PO decisions for every required journey on the corrected build. |

| Q50 | Open two worktrees and two qualified clients on different hosts; attempt to bootstrap a second authority, forge a registration by placing a file and resolve traversal or wrong-suite addresses. | Resolve one canonical identity and mailbox; deny duplicate authority and invalid paths without creating an actor. Observe authenticated client identities and one current runtime. |
| Q51 | Interrupt processing after an agent context mutation but before queue acknowledgement; interrupt portable publication and retry the same event ID, then change its payload. | Recover one mutation and one logical message outcome; preserve and resume pending publication; reject conflicting ID reuse and unconfirmed portable checkpoints. |
| Q52 | Merge distinct proposals from two checkouts against the same expected revision; submit divergent accepted histories, a modified event, a stale checkpoint and a tracked local SQLite file. | Preserve both proposals; accept only the authorized current transition; block divergent, tampered or stale history and local/private data publication. Resolve through the owning authority without rewriting history. |
| Q53 | Reconstruct on a fresh host from approved Git records; omit a referenced artifact, then restore it and attempt to dispatch before revoking the former host. Test disconnected candidate work and a disconnected authority change. | Detect missing evidence; reconstruct complete durable records and compare revisions; do not revive live leases or silently assume pending effects completed. Permit bounded candidates only; reject disconnected authority changes and require reconciliation, fresh authority and LSI revalidation before integration. |

The TA owns the qualification design. Independent Test Developers implement and execute the cases through the suite's actual controls. Collect [independent qualification evidence](software-delivery-governance/validation/integration-requirements.md#qualification-evidence) for every row, including each subcase. A rejected prohibited action passes its case only when the observer also confirms the expected effects. A failed, blocked, missing or unverified case prevents normal application development.

## CI status badge
The repository includes a GitHub Actions workflow at `.github/workflows/software-delivery.yml`. After the first push you will see a badge in the README showing the validation status.

---
*If you encounter any issues with the tools, open an issue in the `software-delivery-governance` folder or contact the admin assistant.*
