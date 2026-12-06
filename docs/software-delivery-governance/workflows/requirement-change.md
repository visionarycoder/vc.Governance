---
title: Requirement Change
address: governance/workflows/requirement-change
type: governance
owner: agent/ceo
status: active
aliases: [requirement-change]
tags: [governance, requirement-change]
version: 1.2.1
last_updated: 2026-12-05
---

# Requirement Change

## Intake and disposition

1. Stakeholders and agents may submit requests, observations or questions through the [suite intake](framework-adoption.md#intake-before-and-after-handoff). Preserve the original input, source, affected outcome or artifact, and proposed change or question. The PM records the proposal and routes it to the accountable owner through [PM-managed messaging](../messaging/messaging-model.md).
2. After product handoff, the PO decides routine product requirements, clarifications and business priorities within the CEO's strategy. Route other decisions to their accountable owners. The CEO sets initial direction and decides changes to the mandate, reserved matters and missing or disputed authority under [authority and escalation](../authority/authority-and-escalation.md). Escalate infeasible requirements through the SA and Leadership Council to the CEO when required.
3. If a proposal needs analysis, the PM creates a bounded analysis assignment. The PO assesses business impact, the SA assesses architectural impact, and the Security Architect and affected AA, TA and DevOps Architect assess impacts in their domains.
4. The owner records the disposition and rationale against the exact proposed revision. The [Scribe](../roles/scribe.md) persists the linked [decision record](../artifacts/decision-records.md). Record a revisit trigger for deferrals. Record clarifications against the current baseline. When a clarification changes approved behavior, process it as a requirement revision.

## Authorize implementation

Link an approved requirement revision to its decision and Change Set. The revision changes the protected-input fingerprint. The PM pauses affected work, invalidates dependent checkpoints and verification evidence, and records affected links and syndromes before resumption.

The PM issues a separate implementation assignment for the approved revision after the applicable [work lifecycle](../work/work-lifecycle.md) gates pass. Reissue affected assignments against the revised baseline before work resumes.
