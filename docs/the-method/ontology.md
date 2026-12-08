---
title: Project Ontology
address: method/ontology
type: method
owner: agent/po
status: active
aliases: [ontology, project-ontology]
tags: [method, ontology, requirements]
version: 1.3.4
last_updated: 2026-12-07
---

# Project Ontology

## Purpose

Every application suite publishes an authoritative ontology as a standalone Markdown artifact. Use `docs/business/ontology.md` for a single ontology. A suite spanning multiple business domains may publish separate artifacts at `docs/business/ontologies/<domain>.md`. Each domain has one authoritative definition per term. Qualify entry addresses by domain and reference shared definitions by address. The Product Owner (PO) owns every domain ontology, including terms, relationships, constraints, aliases and history. The PO approves revisions and the [Scribe](../software-delivery-governance/roles/scribe.md) publishes them through the suite queue. Design documents may supply candidate terms for PO review. Only a published ontology fulfills the prerequisite.

Record business terminology and rules in the ontology. Before approving entries, the PO checks that definitions express business meaning. Record component placement, contract ownership and project layout in System Design and Detailed Design. Preserve any proposed placement directive with its original input and route it through [intake](../software-delivery-governance/workflows/framework-adoption.md#intake-before-and-after-handoff).

## Initial work package

1. During isolated initialization the PM registers PO ontology and requirements intake together. Dispatch both work packages only after readiness. On restart, resume the existing package. Use the CEO's initial direction, original user input, use cases and feature requirements. Preserve the CEO's initial product authority through handoff.
2. The PO extracts the nouns, verbs, distinctions and rules needed to express current behavior. Link each entry to its source revision. Record conflicting statements and unknowns without inventing answers.
3. The PO approves the initial nouns, verbs, definitions and applicable relationships and rules for the first design scope. Approve at least one business domain before design or implementation begins. Publish every domain used by the scope before the PM assigns dependent design work under the [design prerequisite](../software-delivery-governance/workflows/project-delivery.md#dispatch-before-implementation). The PM confirms the publication, exact artifact version and digest, source links and disposition of questions. Record the trigger for any deferral and hold dependent work until the PO resolves it.
4. On later discoveries, the PM creates a follow-up package for the PO or links the proposal to an existing package for the same issue. Include the proposed wording, source, affected entries, consumers and reason. The PO records approval, rejection or deferral and rationale.

## Entry contents

For Markdown, use one level-two heading per entry with the stable address as its heading text. The entry begins at the first byte of that heading and ends immediately before the next level-two heading or at end of file. Use UTF-8 with LF line endings and exactly one trailing LF per entry. Append the next heading without adding a blank line to the preceding entry. Keep document metadata outside entry blocks.

Use a stable address in the form `ontology/<domain>/<term>` with lowercase letters, digits and hyphen separators, such as `ontology/orders/submit-order`. In each entry put `Revision`, `Kind`, `Definition` and `Source` on separate lines in `Label: value` form. Use a positive entry revision and a kind of `noun`, `verb` or `rule`. The front matter of an approved publication records `owner: agent/po`, `status: approved` and the document `version`. Preserve historical revisions and aliases across renames. Distinguish terms by business context when a word has different meanings. See the [standalone example](../../templates/project-delivery/docs/business/ontology.md).

| Field | What to record |
| --- | --- |
| Identity | Address, revision, scope, preferred noun or verb, singular and plural where applicable |
| Meaning | Definition, approved synonyms, prohibited aliases and distinctions |
| Relationships | Related entry addresses, direction and cardinality |
| Behavior | Allowed states, transitions, triggers, preconditions and invariants |
| Evidence | Source requirement, use case, user input or decision in `address@positiveRevision` form |
| Disposition | Record the PO approval and rationale for each published entry. Keep retired entries in revision history and pending, deferred and rejected proposals in work records. |

For example, a business may distinguish submitting an order from accepting it. If the approved rule allows submission only from Draft, record the transition from Draft to Submitted and link the rule to its source. Do not infer acceptance from submission.

## Use and change control

The SA and AAs cite each approved entry by address, revision and digest in System Design and Detailed Design. The SA submits proposals through the PM for the PO to decide. The AA checks contract nouns and verbs against the approved terms. Use CRUD verbs only where the business uses them. Developers use the same vocabulary in handlers, Surface Area entries and diagnostics. The TA checks test requirements and expected outcomes against the same revisions. Test Developers implement the approved tests.

For an existing suite, submit terms embedded in designs as candidates for the PO. The Scribe publishes the approved baseline, the architects update the affected design references and the reviewers approve the affected revisions before the PM resumes dependent work.

Link a revision request to the exact published entry and document digest. Link an addition to the current document digest and a new stable entry address in an already approved domain. Approval of the addition preserves every existing entry byte for byte. A new domain requires approved scope and its initial ontology publication. Record the PO disposition for the request and bind approval to the replacement document bytes. The Scribe confirms publication of those bytes before work consumes the revision. Preserve the request, decision and publication history.

Consumers reference entries instead of maintaining competing definitions. Route conflicts to the PO through the PM. Retain the approved baseline until a revision is authorized. Apply [LSI dependency rules](../software-delivery-governance/validation/logical-software-integrity.md#ontology-dependencies) before resuming affected work.
