---
title: Manager Status Tracker
address: standard/implementation/manager-status
type: implementation-standard
owner: agent/sa
status: active
tags: [manager-status, implementation, standards]
aliases: [manager-status]
version: 1.2.0
last_updated: 2026-12-03
---

# Manager Status Tracker

Track every Manager in the boundary map using the suite’s [authoritative status records](../../software-delivery-governance/artifacts/status-records.md). The Scribe publishes one row per Manager in `docs/plan/status.md` by default. Resolve each ID under `status/manager/` and use its authoritative revision. Use the file revision only when Markdown is the selected source.

```markdown
| ID | State | Assignee | Updated | Notes |
|----|-------|----------|---------|-------|
| M1 | Pass | agent/analysis | 2026‑11‑25 | Analysis manager contract & service added.
| M2 | Pass | agent/trading | 2026‑11‑25 | Trading manager contract & service added.
| M4 | Pass | agent/research | 2026‑11‑25 | Research manager contract & service added.
```

The PM authorizes completion after verification. Submit updates by address and revision through the Scribe.
