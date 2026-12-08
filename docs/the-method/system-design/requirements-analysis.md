---
title: Requirements Analysis
aliases: [Analyze Requirements, requirements-analysis]
tags: [analysis, design, method/system-design, requirements, requirements-analysis, system]
address: method/system-design/requirements-analysis
owner: agent/sa
status: active
version: 1.3.1
last_updated: 2026-12-07
---
# Requirements Analysis

## Goal

Understand the required behavior and expose architectural pressure without converting requirements directly into functional components.

## SA instructions

1. Load the approved requirements relevant to the change.
2. Resolve terminology through the project ontology.
3. Identify required externally observable behavior.
4. Identify stated constraints, quality attributes, integrations and dependencies. Apply the [requirements completeness review](../../software-delivery-governance/workflows/project-delivery.md#review-requirements-before-committing-work) to discover omissions. Obtain decisions from the accountable owners before relying on assumptions.
5. Identify ambiguity or conflict. Escalate requirement questions to the Product Owner rather than reinterpret them.
6. Reference approved [ontology](../ontology.md) entries by revision. Submit gaps, conflicts and suggested terminology through the PM for PO decision. Pause only analysis that depends on unresolved meaning.
7. Separate required behavior and binding constraints from proposed implementation choices in requirements, ontology, prompts and prior implementations. Ontology entries establish business meaning. Proposed component ownership, package placement and call paths require design review under the architecture rules.
8. When an input directs placement or sharing that violates the architecture rules, record the conflict and affected scope. The SA proposes a conforming design and asks the PO, through the PM, to resolve or amend affected requirements or ontology entries. Escalate unresolved architecture or authority conflicts through independent System Design review. Hold affected design approval and implementation until the governing decisions are recorded.
9. Record which existing components, contracts, and Surface entries may be affected.
10. Continue to volatility-analysis for scope with resolved inputs.

## Prohibited

- Do not edit requirements.
- Do not decompose the system by use case, feature, screen, workflow, or requirement grouping merely because those groupings are convenient.
- Do not invent missing requirements or business meanings.
