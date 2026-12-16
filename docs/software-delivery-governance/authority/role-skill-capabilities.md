---
title: Role-Skill Capabilities
address: governance/authority/role-skill-capabilities
type: governance
owner: agent/ceo
status: active
aliases: [role-skill-capabilities]
tags: [governance, authority, roles, skills, capabilities]
version: 1.0.1
last_updated: 2026-12-15
---

# Role-Skill Capabilities

The [role-skill capability map](../../../templates/authority/role-skill-map.json) is the authoritative allow-list of Agentic skills each role may invoke. A dispatched work item cites the role address it is dispatched to and every skill the work invokes. The map is deny-by-default: a role may invoke the baseline skills plus its granted skills, and every other skill is denied. The map is a recorded governance artifact — never prose — and it changes only through a governed change to this repository.

## The map

`templates/authority/role-skill-map.json` carries schema version 1 with three fields:

| Field | Meaning |
| --- | --- |
| `schemaVersion` | The map schema version. Currently `1`. |
| `baseline` | Skills every role may invoke without a grant. |
| `roles` | Per-role-kind grant lists. Keys are role kinds. |

A role kind is the segment after `agent/` in a role address. A parameterized role-document address and a concrete dispatch address resolve to the same kind: `agent/dev/component-id` and `agent/dev/orders` both resolve to kind `dev`. The map carries exactly the fourteen role kinds defined by the [role documents](../roles/).

A role with an empty grant list may invoke baseline skills only. The CEO carries an empty grant list: CEO authority is decision-based and exercised through governance records, not Agentic skills.

Grants are grounded in the duties recorded in the role documents and the [agent work procedure](../work/agent-work-procedure.md). Test-authoring and test-infrastructure skills are granted to the Test Architect and Test Developer kinds. Production-implementation skills are denied to Test Developer kinds, and test-authoring skills are denied to the Developer kind, so test design and test execution stay independent of the code they verify. The `test-driven-development` skill is denied to every role: its implementation-and-test loop combines implementation and test authorship in one actor, which the [separation-of-duties rules](role-combination-waivers.md) do not allow.

## Dispatched work items

A dispatched work item cites its role and skills as a JSON record with exactly the fields `role` and `skills`. The [work-item example](../../../templates/authority/work-item.example.json) records the shape. The `skills` citation is required; a work item that invokes no skill cites an empty array. A duplicate citation or an unexpected field fails the check.

Record optional role guidance in the [approved assignment message](../work/agent-work-procedure.md#optional-role-modules). Apply the existing skill allow-list and citation format to work that uses a module.

## Enforcement

The Governance Validator enforces the map on every dispatched work item:

```
vc-governance-validator --capability <work-item.json> --map <role-skill-map.json>
```

Exit `0` means every cited skill is inside the role's baseline-plus-grants allow-list. Exit `1` names the first citation outside the allow-list. Exit `2` means the arguments are missing or extra.

```mermaid
flowchart LR
    A[PM dispatches work] --> B[Work item cites role and skills]
    B --> C{Capability check}
    C -->|every cited skill allowed| D[Dispatch proceeds]
    C -->|citation outside the allow-list| E[Deny and record the finding]
```

The `tools/check_role_skills.py` check keeps the map consistent: every cited skill must exist in the Agentic skill catalog, the map must cover exactly the role kinds of the role documents, and this document must state the map's authority and enforcement surface. The check runs in governance CI. Governance CI is self-contained, so when the Agentic checkout is absent the skill-existence pass is skipped and reported; pass `--catalog` to enforce the existence pass.

## Suite-side rule enforcement

`tools/check_suite_rules.py --suite <suite-root>` applies the mechanically decidable subset of the suite-side rules to a consuming suite:

- The suite publishes its business ontology under `docs/business/ontology.md` or `docs/business/ontologies/`, owned by `agent/po` with `status: draft` or `approved`, per the [local ontology](../infrastructure/local-ontology.md) rule.
- Every project under `src/ifx/` references `vc.Ifx`, per the [IFX reuse escalation](../workflows/ifx-reuse-escalation.md) workflow.
- The suite's data-access standards record that Access owns query and storage volatility, per the [VBD boundary standard](../../implementation-standards/architecture/architecture-and-vbd-boundaries.md).
