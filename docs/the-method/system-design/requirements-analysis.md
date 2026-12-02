---
title: Requirements Analysis
aliases: [Analyze Requirements, requirements-analysis]
tags: [analysis, design, method/system-design, requirements, requirements-analysis, system]
address: method/system-design/requirements-analysis
owner: agent/sa
status: active
version: 1.1.0
last_updated: 2026-12-02
---
# Requirements Analysis

## Goal

Understand the required behavior and expose architectural pressure without converting requirements directly into functional components.

## SA instructions

1. Load the approved requirements relevant to the change.
2. Resolve terminology through the project ontology.
3. Identify required externally observable behavior.
4. Identify constraints, quality attributes, integrations, and dependencies explicitly stated by authoritative artifacts.
5. Identify ambiguity or conflict. Escalate requirement questions to the Product Owner rather than reinterpret them.
6. Establish or update the basic project ontology from approved requirements and stakeholder terms. The PO owns business definitions and meaning; record synonyms, prohibited aliases, and unresolved terms.
7. Record which existing components, contracts, and Surface entries may be affected.
8. Continue to volatility-analysis.

## Prohibited

- Do not edit requirements.
- Do not decompose the system by use case, feature, screen, workflow, or requirement grouping merely because those groupings are convenient.
- Do not invent missing requirements or business meanings.
