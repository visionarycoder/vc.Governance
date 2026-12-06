---
title: Verification
address: governance/workflows/verification
type: governance
owner: agent/ceo
status: active
aliases: [verification]
tags: [governance, verification]
version: 1.5.1
last_updated: 2026-12-04
---

# Verification

`Approved requirements and design -> TA verification design -> SA conformance gate -> TA plan approval -> Test Dev implementation -> TA evidence acceptance`.

## Verification design and conformance review

The Test Architect is the sole author and owner of verification design. The TA derives unit, black-box, integration, and regression criteria from approved requirements, contracts, and design while remaining independent of Application Architect work.

The TA submits a specific revision with its approved System Design baseline and relevant requirements and contracts. At the separate conformance gate, the Solution Architect records approval or rejection with findings. The SA does not draft, coauthor, or edit the verification design.

If rejected, the TA addresses the findings, records their resolution, and resubmits a new revision. The cycle repeats until a revision passes. The design remains pending throughout, and approval applies to the reviewed revision. Route required System Design changes through System Design governance and disputes through the [existing escalation paths](../authority/authority-and-escalation.md).

## Implementation and evidence acceptance

Use the [integration plan](project-delivery.md#plan-and-prove-integration). Derive independent checks from every applicable quality criterion and each use case. Compare actual effects with the approved success, failure and recovery scenarios. The TA records acceptance against the tested revisions.

Verification results are pinned to exact requirement/input revisions and hashes in the LSI manifest. The verifier must be independent of every implementation author for the requirement being verified. The validator checks trace links in both directions and rejects stale evidence. The Test Architect retains verification-design and evidence-acceptance authority.

The PM assigns test work to a Test Developer who did not contribute to the production behavior under test. Production Developers may run existing tests but must not write or alter their own tests. The TA approves the Test Developer's implementation plan against the SA-approved verification design before writes. The Test Developer implements tests and infrastructure, runs them and submits results. The TA reviews the implementation and coverage against the approved test requirements. A changed expected outcome requires a traceable baseline and a revised verification design through the same conformance gate. Resolve product ambiguity with the PO first. The TA independently accepts the resulting test evidence. A production change does not automatically justify changing a regression test. Route failures by cause to the responsible implementation, component design, System Design, requirement, verification design, or Test Developer through the TA.

Apply the same separation to delivery tooling and recovery mechanisms. The TA specifies test environment requirements, accepts suitability and owns required checks and acceptance evidence. The Infrastructure AA designs shared execution capacity. The Infrastructure Developer provisions it. DevOps binds accepted resources to the pipeline. Assign tests to Test Developers independent of the application and DevOps implementation contributors.
