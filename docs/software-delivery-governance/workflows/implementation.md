---
title: Implementation
address: governance/workflows/implementation
type: governance
owner: agent/ceo
status: active
aliases: [implementation]
tags: [governance, implementation]
version: 1.5.0
last_updated: 2026-12-03
---

# Implementation

`PM assigns work -> Dev loads one work item -> follows references -> reads the Surface Area before building the implementation plan -> the implementation plan is reviewed and approved -> Dev inspects the existing implementation -> makes the minimal correct change, reusing existing shared code when it matches -> Test Developer implements TA-defined tests -> TA checks coverage and evidence -> all unit tests pass -> ready for acceptance`

Follow the [mandatory LSI development gates](../validation/logical-software-integrity.md#mandatory-development-gates) for each transition, including corrections. Before implementation begins, the PM associates the approved LSI manifest and exact input revisions with the Change Set. The implementation plan links requirements to VBD-owned implementation artifacts. Changed protected inputs invalidate dependent checkpoints and verification evidence; the PM pauses affected work and issues a revised assignment before resumption.

Creating code that duplicates existing code is a design flaw, not a completion: see [Clone Detection](clone-detection.md) and [IFX reuse escalation](ifx-reuse-escalation.md).

The [agent work procedure](../work/agent-work-procedure.md) defines when the harness may grant implementation writes and how it detects deviations.
