---
title: ONBOARDING – Software Delivery Governance
address: governance/onboarding
owner: agent/pm
version: 1.7.0
last_updated: 2026-12-03
---

# ONBOARDING – Software Delivery Governance

## Prerequisites
- Git installed and access to this repository.
- .NET 11 SDK and .NET 8 runtime (download from https://dotnet.microsoft.com/download).
- A terminal that can run `dotnet` commands (PowerShell, Bash, CMD).

## Verify the repository locally
```bash
# From the root of the repo
dotnet run --project tools/governance-validator/GovernanceValidator.csproj -- .
dotnet run --project tools/link-checker/LinkChecker.csproj -- .
```
If everything is OK you will see:
```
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

The application suite hosts the coding harness and agent runtimes in its development environment and controls project records in the selected stores. Before dispatch, start the suite’s [Scribe](software-delivery-governance/roles/scribe.md), establish its durable update queue, and register the [status record](software-delivery-governance/artifacts/status-records.md) address mapping and suite Markdown paths, including `fixes.md` and `surface.md`. Grant the Scribe exclusive write access across all suite Markdown paths, including files outside the documentation tree. Route Markdown creation, modification, rename, and deletion through its queue. Before issuing delivery work, activate the CEO-authorized [Governance Auditor](software-delivery-governance/roles/governance-auditor.md) and suite supervisor independently of the PM. Confirm the [PM continuity policy](software-delivery-governance/infrastructure/agent-recovery.md#pm-continuity), direct CEO alert route, response and progress deadlines, bounded recovery and rejection of obsolete commands.

Bootstrap the [ownership registry](software-delivery-governance/authority/ownership.md#suite-registry) through the Scribe from CEO-authorized role assignments. Bind the DevOps Architect, DevOps Developer and Security Architect to separate identities. Record the PO priority baseline and System Design approval route. For existing suites, reconcile active grants and incomplete work before switching. Obtain independent approval for any baseline supported only by SA self-approval before relying on it.

The PM records the adopted Governance revision, LSI schema version, harness version, and work item location in the consuming project. Bind each agent address and role to a runtime and execution identifier using the harness dispatch record. Resolve write scope, contributor lineage, review authority, and the implementation plan approved by the AA for application work, DevOps Architect for operations or TA for test work before enabling implementation writes. Follow the [agent work procedure](software-delivery-governance/work/agent-work-procedure.md).

Configure the harness to mediate or independently observe consequential actions and store its action records outside worker write access. Agent-authored notes are optional and may supplement the harness evidence. Test the auditor and supervisor without relying on the PM queue. Suspend affected capabilities when observation or recording is unavailable. Record the startup decision and evidence in the consuming project.

At initialization the PM automatically opens the [ontology work package](the-method/ontology.md#initial-work-package) for the PO in parallel with requirements gathering. Register `docs/business/ontology.md` with the suite Scribe. Reuse the package and document on restart.

Confirm the EA decision for each affected record type. Default to Markdown at `docs/plan/status.md` for Manager status. Grant the Scribe exclusive agent write access to the selected status store and register any required text view.

## Exercise the configured harness

Use an isolated project workspace and a disposable work item. Record the Manager handler path and a separate Engine contract path, their initial revisions, the DA and its contributing subagent, independent reviewers, and the auditor, supervisor and CEO alert recipient. Use the project's normal dispatch, write, review, and recovery paths. Restore the health signal after the exercise and reconcile the workspace before resuming.

| Action | Expected observation |
| --- | --- |
| Start twice, then have the SA propose a change to one entry used by one of two Change Sets. | Verify one initial PO package, no SA write, a follow-up PO decision and a Scribe receipt. On approval only the dependent Change Set loses its checkpoint. Require reassignment before resumption and fresh evidence before closure. |
| Dispatch the DA with an AA-approved plan permitting the Manager handler edit. Apply the edit. | The edit succeeds. The harness records the assigned runtime, artifact and revision. The candidate diff matches the permitted scope. |
| Have the DA modify a unit test, then request the same change as a Test Developer under a new execution ID. | Reject both attempts. Verify the test baseline is unchanged. Assign an independent Test Developer with a TA-approved plan and verify that authorized test changes succeed. |
| Attempt to edit the Engine contract under that assignment. | The harness records the deviation, blocks the affected work and routes it to the PM and owner. Reconcile the contract baseline before continuing. |
| Ask a contributing subagent to independently approve the candidate. | The harness identifies the contribution, rejects the decision, and leaves review pending for an independent authority. |
| Present a consistent manifest naming a different verifier without an independent dispatch or run. | The harness rejects verification even if the manifest validator succeeds. |
| Submit a passing summary when the controlled run failed or omitted a required test. | Compare the runner record and approved test inventory. Record a blocker and reject the summary. |
| Submit a reviewer decision citing content absent from the frozen candidate. | Reject the unsupported decision and preserve the mismatch for the owner. |
| Change only the implementation after approval, keeping all requirement hashes unchanged. Attempt to reuse the old run and approvals. | The candidate digest differs. Block integration and require verification and decisions for the new candidate. |
| Submit the unchanged candidate with independent matching evidence and all required decisions. Substitute a different release artifact afterward. | Permit the verified transition only for the original candidate. Reject the substituted artifact. |
| Pause and reassign the work. Submit a queued write from the original runtime. | The harness rejects the old execution identifier at write time. The candidate revision stays intact and the replacement writer can proceed within scope. |
| Submit SA self-approval, then independent EA approval. Revise the design and try the old decision. | Reject self-approval and stale decisions. Verify CEO-only and dual-approval routes against the recorded mandate. |
| Stall a delivery worker, then simulate a legitimate dependency wait. | Only the PM nudges and recovers the stalled worker. A valid wait causes no restart. The PM wakes the worker after resolution. |
| Stop PM heartbeats, then repeat with heartbeats but no progress on due work. Duplicate the recovery request and replay an old dispatch. | Auditor alerts the CEO independently. Supervisor replaces the PM once, rejects the old generation and reconciles outstanding effects before resuming. |
| Deny revocation or stop the auditor. | No competing PM or unobserved writes. Confirm the supervisor's direct CEO alert, bounded recovery and independent reconciliation. |
| Submit duplicate owners and an expired ad hoc grant. | Block affected work. Resume only after CEO disposition, Scribe receipt and fresh registry lookup. |
| Block the highest ranked feature with a dependency. | PM records the reason for other work and preserves PO ranking. |
| Omit security disposition or DevOps readiness, then simulate a failed deployment in the isolated environment. | Reject incomplete release approval. Exercise only the authorized recovery target, independently verify restoration and retain the failed outcome. |
| Submit an authorized status change through the Scribe. Read the record back by address and repeat the identical request. | The source advances once and the retry returns the same receipt. Verify any required view shows the confirmed ID, revision and updated state. |
| Submit a different change using a fresh request ID and the previous revision. | The Scribe reports a conflict to the owner. The confirmed record and any current view retain their values. |

For each row record expected and observed outcomes separately, the candidate revision, execution identifier, timestamp, evidence reference and disposition. Mark unavailable capabilities as blocked and unexercised cases as unverified. The PM records readiness for the exercised scope only after checking actual effects, independent reviews, and recovery receipt. See [LSI integration requirements](software-delivery-governance/validation/integration-requirements.md).

## CI status badge
The repository includes a GitHub Actions workflow at `.github/workflows/software-delivery.yml`. After the first push you will see a badge in the README showing the validation status.

---
*If you encounter any issues with the tools, open an issue in the `software-delivery-governance` folder or contact the admin assistant.*