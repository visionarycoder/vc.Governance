---
title: SAP v1 language rules
address: governance/sap/language
owner: agent/pm
version: 1.0.0
last_updated: 2026-12-13
---

# SAP v1 language rules

## Wire and canonical form

A message is one UTF-8 record without a BOM or external line breaks. Use one ASCII space wherever the [grammar](grammar/versions/v1.ebnf) specifies `SP`. The transport supplies record boundaries. `@recipient<<sender#message-id` names the recipient, sender, and optional correlation ID. Durable requests and any messages that are acknowledged, retried, audited, or correlated require a message ID. Resolve sender and recipient through the authenticated suite's registered address bindings. The envelope claims a sender and the transport authenticates it.

The external EBNF terminals `UPPER` and `LOWER` are ASCII A–Z and a–z. `QUOTE` is U+0022 and `BACKSLASH` is U+005C. `STRING-CHAR` is a Unicode scalar U+0020 or greater, excluding U+0022 and U+005C. Escapes use the JSON string repertoire. Reject unpaired surrogate escapes. Encode canonical strings as Unicode with required escapes for quotes, backslashes, and controls. Use the short JSON escape for controls when one exists and lowercase hexadecimal for other escaped control characters.

Read identifiers as complete, case-sensitive strings. Structural strings and identifiers preserve their contents. Recognize a reference by its typed `#` delimiter and subsequent containment segments. A task position uses the reference syntax and must resolve to a terminal `work.task` segment. For scalar values, use an unquoted Boolean, unsigned integer, typed reference, or uppercase symbol. Quote text such as `".NET"` and `"C#"`. Use a nonnegative integer for the token limit. Resolve other constraint values against the adopted framework or approved suite settings. Reject duplicate constraint tokens and duplicate attribute keys. Sort each list by its emitted token or key using ordinal order. Canonical serializers emit primary tokens and preserve record correlation IDs.

The lexicon resolves each symbolic token in its grammar position. `CMP` in an action slot means Compare. `CMP` in a state slot means Complete. Action definitions specify operand arity. Compare requires two distinct operand positions and uses a second typed reference. All other v1 actions take one operand. This categorical lookup separates grammar failures from unknown symbols and wrong-category symbols. For a structural diagnostic, report the error code and position. For a semantic diagnostic, report the code, relevant symbol, category, and resolved concept when available. Use the [error registry](errors/versions/v1.json) for English diagnostic names and descriptions.

## References and facts

Artifact identity may have a stable opaque ID. The address is a typed containment hierarchy in a declared ArtifactSpace. ArtifactContext is the base for a single-segment reference. A multi-segment address is resolved within ArtifactSpace. An artifact revision selects a snapshot separately. Repository URLs, branch names, paths, and physical representations can be tracked independently. Resolve references exactly or report not found, ambiguous, invalid subject, or invalid hierarchy. A rename or move may preserve identity and a historical address alias. Replay uses the pinned context and version that were current when evidence was recorded.

Use allowed parent-child pairs from the [containment registry](ontology/v1/containment.json). Containment requires at most one canonical parent and rejects self-edges and cycles. Relation paths and dependency closure do not assert direct edges. The [relation registry](ontology/v1/relation.json) defines direction and endpoint selectors. Selectors may resolve to exact concept IDs, ontology categories, or a named selector defined in the ontology manifest. The containment registry further constrains `contains`. For `depends-on`, a Task may depend on another Task, while an artifact may depend on another artifact. Reject cross-pair dependencies. A symmetric edge represents one fact with unordered endpoints.

`REQ` requests work or a defined Task. `REP` reports an operation and may include observations. `DECL` asserts a state, relation, or task definition. The result of a request is expected. The result of a report is observed. Constraints govern execution. Attributes carry descriptive correlation or evidence. An authenticated receiver independently evaluates capability, authority, approvals, and scope before acting.

## Work and execution

A Goal expresses desired outcome, a Workflow coordinates a DAG of Tasks, and an Attempt records one execution of a Task. A Task's owner, assigned agent, and active executor are separate facts. Workflow readiness is computed from resolved inputs, applicable constraints, current blockers, and completed dependencies. Reject DAG cycles. All contained Tasks are required in v1. A Workflow completes when all required Tasks complete.

Apply the [lifecycle registry](ontology/v1/workflow.json) separately to Tasks and Attempts. Each Attempt has one Task, and each Task has at most one active Attempt. A terminal Attempt is immutable. A failed Attempt records its own error state. A retry creates a new Attempt only while the Task remains eligible. An explicitly terminal Task cannot reopen through SAP.v1. The runtime and adopted policy determine whether an attempt failure is terminal for its Task. Represent changed artifacts with a produced ChangeSet and explicit affected-artifact links.

## Version and validation

Use a shared parseable protocol to exchange offers. Choose the highest mutually supported stable protocol version by numeric version order. A protocol version has default registry bindings in its manifest. Select any other ontology, lexicon, or error registry explicitly outside the v1 negotiation message and pin the selected versions with durable evidence. A shared protocol version, compatible registries, and recipient capability are independent facts. Negotiation proves compatibility only along the dimensions it checks.

Process wire structure, categorical symbols, ontology, reference resolution, containment, relation validity, lifecycle, and capability or policy in that order. A standalone message can be parsed before its referenced scope and workflow state are loaded. Persist a durable message and its resolved version bindings immutably. Human formatters use the same registries for English names and relation phrases, with a compact sentence, detailed record, or diagnostic view as appropriate. Human-facing documents, operational logs, and audit descriptions use English.
