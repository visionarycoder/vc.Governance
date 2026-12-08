---
title: Documentation Standards
address: standard/implementation/documentation
type: implementation-standard
owner: agent/sa
status: active
tags: [documentation-standards, implementation, standards]
aliases: [documentation-standards]
version: 1.0.1
last_updated: 2026-12-07
---

# Documentation Standards

## Rules

- Update Surface Area entries when public capabilities change.
- Update contract documentation when behavior or compatibility changes.
- Record significant design choices as decision records.
- Document non-obvious invariants and operational constraints.
- Comments explain intent, constraints, or tradeoffs. They do not restate code.
- Keep examples compilable or clearly marked as illustrative.
- Use ontology-approved terms and current canonical addresses.
- Add aliases and rename records when names change.

## Markdown and front matter

Use Obsidian-compatible markup for all authored and edited Markdown. Use standard relative Markdown links for navigation that GitHub or repository tooling must resolve. Use unambiguous wikilinks and other Obsidian syntax where the relevant consumers support them. Preserve syntax required by tooling.

Every time you change a document, update the document version and last-updated date in its front matter using the repository's schema and versioning convention. Keep metadata accurate and preserve stable addresses, identifiers and ownership unless an authorized change requires an update. Use the existing key names and ISO date format. For Governance Markdown, the required YAML keys are `title`, `address`, `owner`, `version`, and `last_updated`.

## Activity diagrams

Author every activity diagram as a fenced `mermaid` flowchart. Give it a defined scope and trace it to the activity, use case or workflow it depicts. Show entry and exit, material actions and decisions. Label every decision outcome and include alternate, failure, timeout and retry paths when they affect behavior. Identify the responsible actor where an action crosses an ownership or execution boundary. Show forks and joins only when parallel work affects outcomes or sequencing. Make clear what must finish before the flow continues.

Keep one flow per diagram. Put detailed conditions or rules in the accompanying text. Review the diagram against the approved requirements, responsible actors and verification scenarios. Confirm all paths continue, deliberately loop or end.

```mermaid
flowchart TD
    entry([Start]) --> submit["Requester submits an application"]
    submit --> complete{"Application complete?"}
    complete -->|Yes| review["Reviewer evaluates the application"]
    complete -->|No| correct["Requester supplies missing information"]
    correct --> submit
    review --> exit([End])
```
