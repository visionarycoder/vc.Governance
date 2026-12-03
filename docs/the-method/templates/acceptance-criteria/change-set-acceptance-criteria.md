---
title: change-set-acceptance-criteria
address: template/acceptance-criteria/change-set
type: template
owner: agent/pm
aliases: [change-set-acceptance-criteria]
tags: [acceptance, change-set-acceptance-criteria, criteria]
version: 1.3.0
last_updated: 2026-12-03
---

# Change Set Acceptance Criteria

## Identity

- Change Set: `change/...`
- PM: `agent/pm`
- Authority Owners:
- Target Revision(s):

## Governance

- [ ] Impact analysis is complete.
- [ ] All affected artifacts are identified.
- [ ] Ownership lookup resolves for every affected authoritative artifact.
- [ ] Current registry grants, PO priority and applicable independent System Design decisions are recorded.
- [ ] Security and privacy impact, affected DevOps review and any risk decisions are current.
- [ ] No blocking audit findings remain. Required independent reviews and approvals are complete.
- [ ] Conflicting work was sequenced rather than executed concurrently.
- [ ] Required work items were created and completed.
- [ ] Downstream work was reevaluated after relevant revision changes.
- [ ] All references resolve.
- [ ] Referenced ontology entries have PO approval and current revision hashes. Changes to meanings, relationships, aliases or rules have been traced to affected consumers and reverified.
- [ ] Required decision records exist.
- [ ] Governance validation passes.

## Activation Gate

- [ ] No failed validation remains.
- [ ] No unresolved blocking message remains.
- [ ] No required work remains incomplete.
- [ ] The coordinated artifact revisions are ready to become authoritative.

## Evidence

- Impact analysis:
- Work items:
- Reviews:
- Decisions:
- Validation result:

## Review decisions

Link the PM assignment, approved plan, observed scope comparison, contributor record, and LSI evidence for the candidate. Add one row per required authority and retain superseded decisions.

| Authority and reviewer | Runtime | Candidate revision | Decision | Findings and disposition | Evidence |
| --- | --- | --- | --- | --- | --- |
| | | | | | |

## Acceptance

- Status: `pending | accepted | rejected`
- PM Closure:
