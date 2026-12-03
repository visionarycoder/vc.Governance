---
title: Agent Recovery
address: governance/infrastructure/agent-recovery
type: governance
owner: agent/ceo
status: active
aliases: [agent-recovery]
tags: [agent-recovery, governance]
version: 1.2.0
last_updated: 2026-12-02
---

# Agent Recovery

Recovery levels are Continue, Resume, Rehydrate, Rebuild, and Rebirth. Every level retains the same agent address. Rebirth destroys untrusted session history and reconstructs the agent from authoritative state. Durable state, checkpoints, and the rehydration flow are defined in [durable context and rehydration](durable-context-and-rehydration.md).

Before replacing a writer, apply the [pause and recovery procedure](../work/agent-work-procedure.md#pause-recover-and-reassign) and reconcile outstanding effects.
