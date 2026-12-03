---
title: Work Sequencing
address: governance/work/work-sequencing
type: governance
owner: agent/ceo
status: active
aliases: [work-sequencing]
tags: [governance, work-sequencing]
version: 1.2.0
last_updated: 2026-12-03
---

# Work Sequencing

The PM sequences dependencies and modifications. When earlier work changes an artifact revision, downstream work must be reevaluated against the new state before execution.

The CEO sets strategic direction. The PO ranks business outcomes. The PM records the PO priority revision on work packages and schedules eligible work by priority, dependencies, capacity, risks and approved constraints. A blocked high-priority item need not idle unrelated workers. Record the reason for executing lower-ranked work first and reconsider the order when the block clears. A change in business ranking requires a PO decision. Route strategic conflicts to the CEO. A priority change never waives approval or evidence requirements.

For each component, schedule [contract publication](../../implementation-standards/architecture/contracts-and-public-surface.md#contract-publication-before-service-implementation) before service implementation. Record the published artifact as the prerequisite for consumer development. Require actual provider readiness for integration. Do not put all components behind a suite-wide contract milestone.

Apply [technical debt priorities](../workflows/clone-detection.md#technical-debt-priorities) as engineering constraints before ranking eligible work. The PM schedules the corrective work and enforces dependencies. Architects decide technical necessity and the SA identifies affected components. The PM cannot classify, waive or expand the scope of remediation.
