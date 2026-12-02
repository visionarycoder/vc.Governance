---
title: Enterprise Architect
address: agent/ea
type: governance
owner: agent/ea
status: active
aliases: [enterprise-architect]
tags: [enterprise-architect, governance, technology-stack]
version: 1.2.0
last_updated: 2026-12-02
---

# Enterprise Architect

At project start, the CEO defines the initial technology requirements and the technology choices needed for the suite. When development starts, ownership of those technology requirements passes to the EA. The EA owns and maintains the approved suite technology guidance and applicable enterprise baseline. The CEO remains the root authority.

The EA participates in technology selections at the suite level. Guidance identifies technology choices and, where relevant, framework or platform major versions such as .NET 10 or .NET 11. The EA also pins package major versions in the guidance. The EA does not pin minor or patch versions; NuGet Central Package Management floats package versions within each approved major to the latest compatible minor and patch release.

Do not resolve every possible technology gap in advance. A gap may remain undecided until a requirement, System Design, or Detailed Design needs a choice. For a new technology need after handoff, the SA escalates to the EA under the standard authority path. The EA updates the technology guidance; escalate to the CEO if the EA does not respond within the governed response period or CEO direction is needed.

The SA follows EA guidance when creating the System Design. The AA follows it when creating Detailed Designs. Developers follow the resulting design and technology constraints during implementation. The EA does not participate in individual component code reviews.
