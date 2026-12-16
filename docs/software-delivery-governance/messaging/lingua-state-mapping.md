---
title: Lingua State Mapping
address: governance/messaging/lingua-state-mapping
type: governance
owner: agent/pm
status: active
aliases: [lingua-state-mapping]
tags: [governance, messaging, lingua]
version: 1.0.0
last_updated: 2026-12-15
---

# Lingua State Mapping

Delivery agents represent Task and Attempt states in Lingua v1. The Lingua token is the canonical name for a state (CEO direction, 2026-12-14). vc.Lingua is a read-only resource for consuming projects; this mapping is consumer-side guidance. The source of truth for states and tokens is the vc.Lingua specification package: the workflow lifecycle table (ontology/software/workflow/v1.yaml) and the Wire and Human lexicons.

## Task states

| Governance fact | Wire token | Human token |
|-----------------|------------|-------------|
| The Task waits for its dependencies. | pen | Pending |
| The dependencies are complete; the Task can start. | sre | Ready |
| Work is in progress. | ac | Active |
| A condition outside the Task stops the work. | sbl | Blocked |
| The work is complete and waits for review. | rev | InReview |
| A reviewer accepted the work. | sap | Approved |
| A reviewer requested changes. | rej | Rejected |
| The Task is finished. | sco | Complete |
| The Task failed. | er | Error |
| The Task was canceled. | sca | Canceled |

## Attempt states

An Attempt has no review states. Review is a Task fact. The Attempt states are Pending, Active, Blocked, Complete, Error, and Canceled. They use the same tokens as the Task states, except rev, sap, and rej.

## Review cycle

The review cycle uses state declarations on Task references.

Example (Wire message):

    Lingua.v1 @dev-a<<reviewer#m12:Decl wo#checkout/wta#validate-auth -> rev

Example (Wire message):

    Lingua.v1 @reviewer<<dev-a#m13:Decl wo#checkout/wta#validate-auth -> sap

The reference validator (vc.Agentic tools/lingua_validate) accepts these messages and checks the declared state against the loaded lifecycle table.

## Rules

1. The Lingua token is the canonical name for a state. A governance document or message that represents a Task or Attempt state uses the Lingua token.
2. vc.Lingua is read-only for consuming projects. A state-vocabulary change happens in vc.Lingua under CEO direction; a suite does not edit the specification.
3. A state declaration names the target state. The lifecycle table in vc.Lingua defines the valid transitions.
4. Lingua records workflow facts. Lingua does not grant authorization.
5. Readiness gates (ready, design, planned) are dispatch controls in vc.Framework. They are not Lingua states. Do not mix the two meanings (vc.Lingua docs/locked-terms.md, entry "gate").