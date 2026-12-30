---
title: Clone Detection
address: governance/workflows/clone-detection
type: governance
owner: agent/ceo
status: active
aliases: [clone-detection]
tags: [clone-detection, governance, ifx]
version: 1.2.0
last_updated: 2026-12-29
---

# Clone Detection

## Mandatory prevention

Protected delivery must prevent a second implementation of behavior that can share an authoritative owner. Apply this policy before drafting, at every managed source change, at package acceptance and at integration. Cover production, tests, infrastructure, scripts, build logic, templates, generated output, corrections and delegated work. Apply the same controls across agents, harnesses, machines, worktrees and branches. A plan, parser result, similarity score or later scan alone cannot authorize a write.

Use the adopted [code reuse protocol](https://github.com/visionarycoder/vc.Lingua/blob/034030162263b8f83e0c8f2d9ccd66f0eaf3f42a/docs/code-reuse-protocol.md) and [eleven action contracts](https://github.com/visionarycoder/vc.Lingua/blob/034030162263b8f83e0c8f2d9ccd66f0eaf3f42a/docs/code-reuse-actions.md). These references identify the reviewed contract revision. Qualify any replacement before use. Resolve each actor through the [ownership registry](../authority/ownership.md#suite-registry). A protocol role describes a function under existing assignments. It creates no new authority. The protected host enforces decisions. The Scribe remains the sole agent writer of governed records.

### Coverage and readiness

**DP-01.** Before enabling implementation, reconcile the suite inventory against the actual source and approved read-only dependencies. Include active work, authorized uncommitted changes, provisional candidates and current reservations. Identify every source occurrence by repository, immutable revision or snapshot, project, relative path, namespace, symbol, signature, span, build context and digest where applicable. Classify exclusions with owner, reason and evidence. Never exclude required source to obtain a passing result. Record existing duplicate groups as findings. A baseline grants no permission to add another occurrence.

**DP-02.** Require complete intent and source embeddings for each indexed method, including every chunk. Record the behavior description, normalization and model revisions, exact and structural fingerprints, comparison thresholds and coverage limits. Preserve links to the original source. Use qualified language analysis for other artifacts. Record a pending intent separately from reusable code. An independent reconciler must verify the inventory, journal position, live locations, representations and profile compatibility. A maintainer cannot certify its own generation. Missing coverage, a stale generation, unsupported required analysis, an unobserved effect or an unavailable control blocks affected writes. If the impact cannot be bounded, suspend all implementation writes.

### Before drafting

**DP-03.** During read-only planning, the assigned worker must use RegisterIntent and SearchIntent for each independently reusable behavior. Bind the work item, approved requirements, ontology, expected inputs, outputs, failures, side effects, ownership and scope. Search by behavior before source exists. Consult the [Surface Area](../artifacts/surface-area.md), actual implementations, shared contracts, approved plans and competing claims. Preserve ordered candidates and zero-match evidence. An unresolved hit requires a hold and review. A competing claim requires a hold and fresh search after release. Missing coverage cannot produce a clear result.

**DP-04.** After the [implementation plan](implementation.md#plan-evidence) and assignment checks pass, require ReserveCapability. The host must repeat the search and serialize overlapping claims as one decision. Admit at most one live holder per behavior and scope. Bind the lease to the authenticated assignee, execution, baseline and host sequence. Only that holder may draft the scoped change in isolation. A reservation never permits persistence. Require ReleaseReservation on completion, cancellation or supersession while the lease is active. Fence expired or superseded executions immediately. Reconcile pending effects before reassignment. A replacement must search and reserve again.

### Before and after each write

For these controls, a proposal is isolated only when it cannot change the managed source, staging area, protected references or another worker's inputs. On disconnection, previously delegated work remains subject to its original scope and lease. No disconnected proposal can authorize a managed change.

**DP-05.** Require CompareImplementation on the complete proposed tree before persisting any part. Compare observed behavior with registered intent. Check exact content, structure, both embedding sets, existing occurrences, pending changes, generated output and copies assembled across edits or files. Evaluate each signal independently. An exact or structural hit survives a low semantic score. Group matches by source occurrence and retain each location. Hold drift for revised intent and plan review. Hold unresolved matches for ReportDuplicate. Neither outcome permits a source change.

**DP-06.** Only the protected host may act on AuthorizeWrite. Recheck the authenticated execution, approvals, coverage, lease, holds, applicable plan, policy, baseline, generation and exact proposed bytes at the point of effect. Consume the grant once for the checked change. Deny direct editor, shell, generator, subprocess, alternate checkout, staging and protected reference bypasses. Record the decision before mutation and independently observe the resulting digest. A timeout, restart, disconnected session or repeated receipt cannot confer authority. On interruption, quarantine uncertain effects and reconcile before retry. An unauthorized effect is a P0 integrity finding.

**DP-07.** Journal every source change. Withdraw superseded locations with InvalidateIndexEntry. Use IndexImplementation for new and changed occurrences. Include moves, deletions, dependency changes, branch changes and regenerated output. Require ReconcileIndex against independent source evidence at the same watermark before activating a generation. Publish both representations and metadata together. Keep affected work on hold across gaps and incomplete replacements. Provisional work must be discoverable by competing agents but remains ineligible for reuse as an accepted contract. Promote only the verified integrated revision.

## Architectural resolution

An exact match identifies equal content. A structural match identifies equivalent syntax under the recorded normalization rules. A functional match identifies equivalent observable behavior. A partial match covers only some obligations. These classifications can overlap. A duplicate requires a second implementation and a justified common owner. An authorized call, an edit to the owning body or a move that removes its original body can pass after verification of the complete result. A rename alone cannot justify keeping two implementations.

**DP-08.** Use ReportDuplicate to open a finding for every unresolved candidate, including legacy and post-write findings. Link the original and proposed locations or pending intent, triggering evidence, affected scope, dependencies and hold. The Developer stops affected work. The owning architect examines behavior. The suite-local IFX Application Architect (IFX AA) records the independent assessment. The Solution Architect (SA) decides cross-component ownership and dependencies. Apply [cross-component reuse](cross-component-reuse.md) and the [closed call hierarchy](../../implementation-standards/architecture/architecture-and-vbd-boundaries.md#call-hierarchy-closed-list). Discovery never exposes private handlers or authorizes a lateral call. If legal access is unavailable, hold both copying and the proposed dependency until the SA approves a legal route.

**DP-09.** ResolveDuplicate records the authorized disposition against the exact finding. Compare contract obligations, failures, invariants, side effects and reasons for change. Apply the following release conditions separately to each finding.

| Disposition | Required decision and evidence before resumption |
| --- | --- |
| Reuse | Identify the authoritative owner, permitted contract or local method and intended caller. Verify the proposed call. Reject a replacement body. |
| Extend | Isolate the uncovered behavior. Obtain owner approval for a compatible change or a separately scoped gap. Verify existing callers and assign only the approved scope. |
| Consolidate | Record the responsible owner, affected callers, migration order and corrective work. For shared technical behavior follow [IFX escalation](ifx-reuse-escalation.md). Keep business rules with their owning components. Verify migration, removal and regression results before dependent work resumes. |
| Distinct | Record the behavioral difference or independent volatility and the exact reviewed occurrences. Keep the decision available for audit. A dismissal cannot apply to an unreviewed occurrence. |

For a proposed change, permit only the authorized corrective assessment or isolated revision while its original proposal remains blocked. Apply all checks to the correction itself. A disposition alone cannot authorize a write. The PM reconciles dependencies and assignments after the responsible owners satisfy the conditions. Require fresh admission checks and retain unrelated holds. Invalidate affected decisions when evidence, ownership, requirements, source, baseline or policy changes.

## Independent analysis

After the Developer completes each implementation package, run the suite's duplicate code analyzer independently of the contributors against the frozen candidate and the rest of the suite. Include production, tests, infrastructure and generated code. Record the candidate digest, comparison baseline, run ID, tool configuration, coverage, limitations and source locations for each possible match. Preserve a successful zero-match result. A failed, incomplete or stale scan cannot establish absence of duplicates. Repeat analysis after corrections and on the final integrated increment to catch parallel changes.

The suite-local IFX AA critiques each potential reuse finding against actual behavior, ontology, ownership, volatility and the [Surface Area](../artifacts/surface-area.md). Record a reasoned dismissal, return local cleanup to its architect or submit a shared capability proposal through [IFX reuse escalation](ifx-reuse-escalation.md). For example, identical calculations governed by different business rules may need to evolve independently. Similarity alone cannot authorize extraction. The analyzer reports evidence and cannot assign work or approve changes.

Bind each IFX AA disposition to the exact scan and finding. Bind each SA decision to the exact proposal revision and its candidate digest. A changed candidate or comparison baseline requires a fresh independent scan and new decisions for the findings and proposals in use. Preserve the earlier evidence and decisions in the work record.

**DP-10.** The Test Architect (TA) defines equivalence, preservation and regression criteria. Independent Test Developers verify actual behavior and callers. The controlled runner must obtain the exact candidate independently. Exclude contributors and their delegation lineage from verification and self-disposition across roles, restarts and harnesses. Apply the [independent evidence rules](../validation/logical-software-integrity.md#independent-evidence). The Governance Auditor verifies the evidence and holds without accepting technical work. An authorized role combination cannot waive these checks.

**DP-11.** Retain the exact Wire request and response, identity and delegation, work and execution IDs, plan and requirement revisions, claim, analyzer inputs, original locations, grant, consumption, observed diff and resulting digest. Link index checkpoints, findings, dispositions, approvals, independent runs, corrective work and Scribe receipts. Preserve rejected attempts, replay outcomes and earlier revisions outside contributor control. Restrict source evidence to authorized readers. For restricted matches return an opaque hold reference. No disclosure or bypass follows from insufficient access.

**DP-12.** Deny package acceptance, promotion, merge, release and closure when applicable evidence is missing, stale, contradictory or unverified. Before merge, scan the exact prospective integration against the current comparison baseline, including parallel work. Invalidate approval after any relevant change and repeat the checks. Verify that the actual integrated tree matches the approved result. Quarantine divergence and block downstream use. A previously missed confirmed duplicate in a new change requires correction before acceptance. A legacy debt deferral cannot cover a new copy.

## Technical debt priorities

The responsible architect classifies confirmed findings within their discipline. The SA decides cross-component scope and technical dependencies. Apply the highest applicable priority. The PM creates linked [corrective work items](../artifacts/surface-area.md#corrections-and-publication) from those decisions and schedules them ahead of work that would spread the problem. The PO retains business ranking among eligible items. Unrelated work may continue.

| Priority | Finding | Required action |
| --- | --- | --- |
| P0 | Architecture violation or integrity failure | Block affected work immediately. Require correction and independent verification before continuing. |
| P1 | Confirmed duplication or approved reuse opportunity | Resolve in this increment before dependent development continues. Allow the corrective work itself. |
| P2 | Unnecessary complexity, redundant abstraction or dead code | Correct and verify before increment closure. |
| P3 | Optional improvement or cosmetic cleanup | Record in the backlog for prioritization. |

Only a documented architectural justification and explicit CEO approval can defer a P1 or P2 closure obligation. Record the exact finding, affected revisions, risk, owner, follow-up ticket and due increment. Keep the debt visible. A deferral cannot clear a P0, permit a missing prerequisite, waive independent verification or authorize further duplication. Recheck scope and validity before relying on any exception.

## Increment closure

The Governance Auditor checks the following evidence independently. Record a blocking finding for missing, stale or inconsistent evidence. The PM closes the increment only when the harness confirms all checks and existing acceptance gates pass.

- The pre-increment [reuse review](implementation.md) and approved plans cover the delivered work.
- The protected record connects every applied change to its intent, search, reservation, comparison, consumed grant, observed result and reconciled index.
- Independent scans cover the final revisions. The IFX AA has evaluated every candidate match and the SA has decided each cross-component proposal.
- Every P0 is resolved. Every P1 and P2 has verified remediation or a valid exception. P3 items are traceable to the backlog.
- Compare actual callers with the approved migration list. For completed migrations confirm obsolete copies are removed. Account for any remaining copies under valid exceptions. Verify the authoritative Surface Area is current and independent regression evidence demonstrates preserved behavior.
- Reconcile findings, tickets, owner decisions and Scribe receipts against the final candidate. Reopen affected checks on changes. The auditor reports compliance and holds. Acceptance remains with the designated owners.
