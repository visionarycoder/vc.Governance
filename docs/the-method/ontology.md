---
title: Project Ontology
address: method/ontology
type: method
owner: agent/po
status: active
aliases: [ontology, project-ontology]
tags: [method, ontology, requirements]
version: 1.1.0
last_updated: 2026-12-02
---

# Project Ontology

## Purpose

The project ontology records the business terms and concepts used in requirements and contracts. It gives the CEO, PO, SA, AA, developers, and Test Architect a shared vocabulary for describing behavior and responsibilities.

## Requirements-gathering baseline

During requirements gathering, establish a basic ontology from CEO direction, stakeholder language, and approved requirements. The PO owns business meaning and approves business-term definitions. Record known synonyms and terms that must not be treated as synonyms. Raise ambiguous or conflicting language to the PO; do not silently select a meaning.

Use the smallest vocabulary sufficient to express current requirements. Leave unknown concepts open until the requirements need them.

| Term | Definition | Synonyms or prohibited aliases | Related terms | Source or owner | Status |
|------|------------|--------------------------------|---------------|-----------------|--------|
| | | | | | |

## System Design refinement

During System Design, the SA may tighten definitions, relationships, and architecture terms needed to define component responsibilities and contracts. The SA preserves PO-approved business meaning. A proposed change to a business definition or synonym returns to the PO for resolution and approval.

The ontology may include:

- business concepts and definitions;
- approved singular and plural forms;
- synonyms, aliases, and prohibited aliases;
- relationships between business concepts;
- architecture and component terms introduced by System Design;
- provenance to the requirement or decision that established a term.

## Contract and implementation use

- Contract nouns, verbs, and operation names follow the approved ontology.
- Use CRUD verbs only when the business ontology uses them.
- Use terms consistently in requirements, contracts, handlers, Surface Area, tests, and diagnostics.
- Keep implementation-only names out of the business ontology unless they become shared design terminology.

## Change control

The PO approves changes to business terms and their meanings. The SA may update architecture terminology during System Design and asks the PO to approve any change that affects business meaning. Record material decisions through the governed change process.
