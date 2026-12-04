---
title: Project Ontology
address: method/ontology
type: method
owner: agent/po
status: active
aliases: [ontology, project-ontology]
tags: [method, ontology, requirements]
version: 1.2.1
last_updated: 2026-12-04
---

# Project Ontology

## Purpose

The application suite maintains one authoritative ontology at `docs/business/ontology.md`. The Product Owner (PO) owns the entire ontology, including business and architectural terms, relationships, constraints, aliases and history. Only the PO decides what an entry means and approves revisions under the established ownership rules. The [Scribe](../software-delivery-governance/roles/scribe.md) writes authorized Markdown through the suite queue.

## Initial work package

1. During isolated initialization the PM registers PO ontology and requirements intake together. Dispatch both work packages only after readiness. On restart, resume the existing package. Use the CEO's initial direction, original user input, use cases and feature requirements. Preserve the CEO's initial product authority through handoff.
2. The PO extracts the nouns, verbs, distinctions and rules needed to express current behavior. Link each entry to its source revision. Record conflicting statements and unknowns without inventing answers.
3. The PO approves resolved entries and submits them to the Scribe with the expected revision. The PM checks the receipt, source links, affected work and disposition of open questions before closing the package. A recorded deferral includes the trigger for revisiting it. Block only work that needs an unresolved meaning.
4. On later discoveries, the PM creates a follow-up package for the PO or links the proposal to an existing package for the same issue. Include the proposed wording, source, affected entries, consumers and reason. The PO records approval, rejection or deferral and rationale.

## Entry contents

For Markdown, use one level-two heading per entry with the stable address as its heading text. The entry begins at the first byte of that heading and ends immediately before the next level-two heading or at end of file. Use UTF-8 with LF line endings and exactly one trailing LF per entry. Append the next heading without adding a blank line to the preceding entry. Keep document metadata outside entry blocks.

Use a stable address such as `ontology/order/submit` and an independent positive revision per entry. Preserve each historical revision and retain aliases across renames. Distinguish terms by business context when the same word has different meanings.

| Field | What to record |
| --- | --- |
| Identity | Address, revision, scope, preferred noun or verb, singular and plural where applicable |
| Meaning | Definition, approved synonyms, prohibited aliases and distinctions |
| Relationships | Related entry addresses, direction and cardinality |
| Behavior | Allowed states, transitions, triggers, preconditions and invariants |
| Evidence | Source requirement, use case, user input or decision with revision |
| Disposition | Approved or retired, with PO decision and rationale. Keep pending, deferred and rejected proposals in work records. |

For example, a business may distinguish submitting an order from accepting it. If the approved rule allows submission only from Draft, record the transition from Draft to Submitted and link the rule to its source. Do not infer acceptance from submission.

## Use and change control

The SA consumes approved entries in System Design and submits proposals through the PM. The SA cannot edit, approve or override ontology entries. The AA checks contract nouns and verbs against the approved terms. Use CRUD verbs only where the business uses them. Developers use the same vocabulary in handlers, Surface Area entries and diagnostics. The TA checks test requirements and expected outcomes against the same revisions. Test Developers implement the approved tests.

Consumers reference entries instead of maintaining competing definitions. Route conflicts to the PO through the PM. Retain the approved baseline until a revision is authorized. Apply [LSI dependency rules](../software-delivery-governance/validation/logical-software-integrity.md#ontology-dependencies) before resuming affected work.
