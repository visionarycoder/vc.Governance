---
title: Developer Implementation Checklist
address: checklist/developer/implementation
type: implementation-standard
owner: agent/sa
status: active
tags: [developer-implementation-checklist, implementation, standards]
aliases: [developer-implementation-checklist]
version: 1.7.0
last_updated: 2026-12-03
---

# Developer Implementation Checklist

## Before implementation

- [ ] Resolve the assigned work item by address and load the assigned revision.
- [ ] Resolve the requirement, design, contract, and Surface Area addresses.
- [ ] Confirm artifact ownership.
- [ ] Inspect the existing implementation and relevant suite surface.
- [ ] Before planning and on resumption, check the component, Surface Area, suite-local IFX and read-only `vc.Ifx`. Record the [five plan answers](../../software-delivery-governance/workflows/implementation.md#plan-evidence).
- [ ] Read applicable EA technology guidance and the AA Detailed Design.
- [ ] Obtain AA review and approval of the implementation plan before writing code.
- [ ] Implement the assigned Contract first. Before Service work, verify the published revisions and digests for the owned and consumed contracts. Keep consumer references independent of provider service projects.
- [ ] Confirm that no parallel work modifies the same authoritative artifact.

## During implementation

- [ ] Reuse, extend, consolidate or simplify within authority before adding code. Exclude speculative abstractions, unused extension points and redundant wrappers.
- [ ] Reuse existing shared code that matches the need instead of duplicating it ([clone detection](../../software-delivery-governance/workflows/clone-detection.md)).
- [ ] Preserve VBD and component boundaries.
- [ ] Implement the AA-approved handler interfaces and dispatch mappings. Register concrete handlers through DI, update internal Surface Area entries through the Scribe and report missing mappings to the AA.
- [ ] Use approved technologies, framework targets, and dependencies. Apply EA-approved majors in CPM through assigned package work. Let NuGet resolve minor and patch versions under the [package standard](../verification-and-delivery/package-and-dependency-management.md).
- [ ] Stop and escalate through the AA when a required technology choice is not covered by EA guidance; do not introduce it before the decision is recorded.
- [ ] Identify changed behavior and route needed test changes to the TA via the PM.
- [ ] Keep unrelated artifacts out of working context.
- [ ] Stop and message the AA when the design is insufficient or conflicting.

## Before ready-for-review

- [ ] Submit the actual candidate and reference the [approved plan and assignment](../../software-delivery-governance/work/agent-work-procedure.md). Report scope mismatches to the PM.

- [ ] Build succeeds.
- [ ] Analyzers and formatting checks pass.
- [ ] Unit tests pass.
- [ ] Coverage requirements are met.
- [ ] Documentation and Surface Area entries are current.
- [ ] Decisions and exceptions are recorded.
- [ ] No secret or sensitive data was introduced.
- [ ] The work item lists changed revisions.
