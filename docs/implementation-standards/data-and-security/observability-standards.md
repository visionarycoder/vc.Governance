---
title: Observability Standards
address: standard/implementation/observability
type: implementation-standard
owner: agent/sa
status: active
tags: [implementation, observability-standards, standards]
aliases: [observability-standards]
version: 1.1.0
last_updated: 2026-12-03
---

# Observability Standards

The SA defines suite quality constraints. The DevOps Architect owns production monitoring, alerts and operational thresholds. The AA defines component telemetry under Security Architect privacy constraints. Independent governance observation stays outside the PM and delivery workers.

## Rules

- Emit structured logs with stable event names.
- Propagate correlation and trace context across approved boundaries.
- Define service-level health signals for hosted workloads.
- Distinguish operational events, audit events, and diagnostic detail.
- Use metrics for rates, latency, saturation, failures, and key business outcomes when required.
- Keep telemetry volumes bounded.
- Avoid sensitive data by default.
- Make failures diagnosable without attaching a debugger to production.
