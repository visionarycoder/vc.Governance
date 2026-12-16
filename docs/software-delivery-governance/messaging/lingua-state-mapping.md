---
title: Lingua State Mapping
address: governance/messaging/lingua-state-mapping
type: governance
owner: agent/pm
status: active
aliases: [lingua-state-mapping]
tags: [governance, messaging, lingua]
version: 1.0.1
last_updated: 2026-12-15
---

# Lingua State Mapping

A project that selects Lingua renders committed workflow facts with its adopted vc.Lingua specification. Resolve state names, Wire tokens, and Human terms from the selected [Software workflow table](https://github.com/visionarycoder/vc.Lingua/blob/main/ontology/software/workflow/v1.yaml) and the [registered lexicons](https://github.com/visionarycoder/vc.Lingua/blob/main/language/versions/v1.yaml). These links locate the sources. Use the exact Lingua revision in the project's adopted configuration.

## Task states

The [work lifecycle](../work/work-lifecycle.md) and the recorded owner decisions determine which facts a project can publish. The following table maps committed Scribe transitions to semantic identifiers. Resolve tokens from the selected lexicon when rendering the facts.

| Committed transition | Lingua semantic identifier |
| --- | --- |
| In Progress | `state.active` |
| Ready for Review | `state.inreview` |
| Accepted | `state.approved` |
| Completed | `state.complete` |
| Blocked | `state.blocked` |

Requested, Defined, and Assigned do not establish a Lingua Task state in this mapping. Preserve those facts in the existing project records and use the configured plain or historical notification path.

## Attempt states

Use the Attempt lifecycle in the adopted Software workflow table. An Attempt can report its own progress or failure. Keep product and verification review decisions on the Task. Preserve the original approved record when an Attempt is retried.

## Review cycle

A Task that waits for review uses the semantic identifier `state.inreview`. Use `state.approved` or `state.rejected` after the responsible reviewer records the applicable decision. Reserve `state.ready` for work whose dependencies permit it to start. Use the [Lingua message guide](https://github.com/visionarycoder/vc.Lingua/blob/main/docs/reading-lingua.md) for complete messages.

## Rules

1. Preserve the current grant, review assignment, authorized decision, and exact evidence references. A message reports a fact from these records. The message grants no authority.
2. With Lingua enabled, resolve message conformance and ontology rules using the adopted vc.Lingua assets. The runtime resolves live artifact references and checks workflow facts. Continue to apply the [message lifecycle](message-lifecycle.md) and project authority rules.
3. With Lingua disabled, continue the authorized delivery process with plain records or the format already approved for the project. Preserve existing historical envelopes and receipts.
4. Use the `ready`, `design`, and `planned` readiness gates from [project delivery](../workflows/project-delivery.md#dispatch-before-implementation) for protected dispatch decisions. Store those decisions in project records.
