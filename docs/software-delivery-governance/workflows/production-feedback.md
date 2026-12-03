---
title: Production Feedback
address: governance/workflows/production-feedback
type: governance
owner: agent/ceo
status: active
aliases: [production-feedback]
tags: [governance, production-feedback]
version: 1.1.0
last_updated: 2026-12-03
---

# Production Feedback

The DevOps Architect owns production monitoring, incident coordination and recovery design. The DevOps Developer monitors the deployed revision and executes the authorized runbook. Route product observations to the PO, architecture to the SA, component defects through the AA, verification to the TA, and security or privacy events immediately to the Security Architect. The PM coordinates work and records the incident, environment, observed effects, responsible owners and decisions.

1. Halt promotion, preserve evidence and identify the last confirmed state. Alert the PM and DevOps Architect. Escalate unclear authority or unresolved risk to the CEO.
2. A standing PM assignment may preauthorize a bounded rollback or restoration with explicit triggers, target, expiry and independent evidence. Execute only within those limits and the current PM generation. If the PM stalls, invoke [PM continuity](../infrastructure/agent-recovery.md#pm-continuity). Continue observation and alerts. Never guess an outcome, repeat an uncertain operation or execute an unapproved recovery.
3. The DevOps Architect verifies restored service and data integrity from independent observations. The TA accepts applicable regression evidence and the Security Architect confirms affected controls. The PM closes the incident only after these dispositions, outstanding risks and follow-up work are recorded. Route fixes through the normal Change Set and release gates.
