---
title: Requirements Analysis
aliases: [Analyze Requirements, requirements-analysis]
tags: [analysis, design, method/system-design, requirements, requirements-analysis, system]
address: method/system-design/requirements-analysis
owner: agent/sa
status: active
version: 1.3.0
last_updated: 2026-12-03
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
7. Record which existing components, contracts, and Surface entries may be affected.
8. Continue to volatility-analysis.

## Prohibited

- Do not edit requirements.
- Do not decompose the system by use case, feature, screen, workflow, or requirement grouping merely because those groupings are convenient.
- Do not invent missing requirements or business meanings.
