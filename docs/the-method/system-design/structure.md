---
title: Structure
aliases: [System Structure, structure]
tags: [contracts, design, method/system-design, structure, system]
address: method/system-design/structure
owner: agent/sa
status: active
version: 1.0.1
last_updated: 2026-12-07
---
# Structure

## Goal
Define how decomposed components are organized and exposed without weakening ownership boundaries.

## SA instructions
- Assign each component a single architectural responsibility derived from volatility.
- Define the allowed direction of dependencies.
- Define which interactions require contracts.
- Define suite-wide interaction constraints and identify each owning component's contract responsibilities.
- Preserve explicit architectural layers where they constrain allowed collaboration.
- Require globally addressed artifacts for components, contracts, and Surface entries.
- Pass component-level Detailed Design responsibility to the owning AA.

## Boundary type inventory

In the System Design, list affected public contracts and their exchanged types or schemas. Reuse authoritative Surface Area entries when they contain the required facts. Trace operation parameters, results, event payloads, and domain-bearing types exposed through wrappers or generic arguments. For each entry record the interaction, defining project or artifact, single owner, approved consumers and the contract revision or proposed revision. Record technical wrappers with their own technical owner. A type with competing definitions or no accountable owner blocks approval of the affected interaction.

The AA traces exact public signatures to this inventory in Detailed Design. Route ownership or interaction changes back through System Design review.

## Output
An updated System Design describing components, boundaries, permitted relationships, and system-level constraints.
