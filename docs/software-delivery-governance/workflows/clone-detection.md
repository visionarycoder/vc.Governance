---
title: Clone Detection
address: governance/workflows/clone-detection
type: governance
owner: agent/ceo
status: active
aliases: [clone-detection]
tags: [clone-detection, governance, ifx]
version: 1.1.1
last_updated: 2026-12-06
---

# Clone Detection

## Independent analysis

After the Developer completes each implementation package, run the suite's duplicate code analyzer independently of the contributors against the frozen candidate and the rest of the suite. Include production, tests, infrastructure and generated code. Record the candidate digest, comparison baseline, run ID, tool configuration, coverage, limitations and source locations for each possible match. Preserve a successful zero-match result. A failed, incomplete or stale scan cannot establish absence of duplicates. Repeat analysis after corrections and on the final integrated increment to catch parallel changes.

The suite-local IFX AA critiques each potential reuse finding against actual behavior, ontology, ownership, volatility and the [Surface Area](../artifacts/surface-area.md). Record a reasoned dismissal, return local cleanup to its architect or submit a shared capability proposal through [IFX reuse escalation](ifx-reuse-escalation.md). For example, identical calculations governed by different business rules may need to evolve independently. Similarity alone cannot authorize extraction. The analyzer reports evidence and cannot assign work or approve changes.

Bind each IFX AA disposition to the exact scan and finding. Bind each SA decision to the exact proposal revision and its candidate digest. A changed candidate or comparison baseline requires a fresh independent scan and new decisions for the findings and proposals in use. Preserve the earlier evidence and decisions in the work record.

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
- Independent scans cover the final revisions. The IFX AA has evaluated every candidate match and the SA has decided each cross-component proposal.
- Every P0 is resolved. Every P1 and P2 has verified remediation or a valid exception. P3 items are traceable to the backlog.
- Compare actual callers with the approved migration list. For completed migrations confirm obsolete copies are removed. Account for any remaining copies under valid exceptions. Verify the authoritative Surface Area is current and independent regression evidence demonstrates preserved behavior.
- Reconcile findings, tickets, owner decisions and Scribe receipts against the final candidate. Reopen affected checks on changes. The auditor reports compliance and holds. Acceptance remains with the designated owners.
