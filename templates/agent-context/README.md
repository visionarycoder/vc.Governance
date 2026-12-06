---
title: Agent Context Templates
address: governance/templates/agent-context
owner: agent/pm
version: 1.9.0
last_updated: 2026-12-04
---

# Agent Context Templates

Blank, non-normative starting shapes for an agent's durable context, as described in [durable context and rehydration](../../docs/software-delivery-governance/infrastructure/durable-context-and-rehydration.md).

The context examples are templates. The recovery policy supplies approved defaults for suite adoption. Real local logs and checkpoints are hosted by the application suite (for example `.agentic/local/agents/sa/`). The registered manifest and approved portable events belong under `.agentic/shared/`. Use the [runtime directory](../../docs/software-delivery-governance/infrastructure/durable-context-and-rehydration.md#agent-runtime-directory); the examples below describe the local stream, not the Git merge format. Exclude `.agentic/local/` from Git, including database sidecars, and validate the staged portable record set before acceptance.

| File | Use |
|------|-----|
| [recovery-policy.json](recovery-policy.json) | Default thresholds and retry limits for [agent recovery](../../docs/software-delivery-governance/infrastructure/agent-recovery.md#recovery-policy). |
| `manifest.json` | Identity snapshot for a new agent address. A cache that can always be rebuilt from the log. |
| `event.jsonl` | One example event per type. Real logs are append-only, one JSON object per line. |
| `checkpoint.json` | Derived snapshot at a given event sequence. Disposable. |

Scope each store to one suite. Match the suite and canonical address before loading a [virtual actor](../../docs/software-delivery-governance/infrastructure/agent-identity-and-persistence.md). A new manifest starts registered. Before sleep capture pending effect references, holds, next checks and the next safe action. Refresh these from authoritative records on wake. A cached status or old runtime ID cannot restore execution authority.

## Event fields

| Field | Meaning |
|-------|---------|
| `seq` | Strictly increasing integer per address, starting at 1. |
| `ts` | UTC timestamp, ISO 8601. |
| `address` | Address of the log owner, for example `agent/sa`. |
| `type` | One of `identity`, `work-assigned`, `work-state`, `message-received`, `message-resolved`, `decision`, `artifact-revision`, `knowledge`, `checkpoint`, `recovery`. |
| `subject` | Address of the thing the event is about, or `null`. |
| `refs` | Addresses only, never file paths. |
| `payload` | Small type-specific data. Large content stays in artifacts and is referenced by address. |
| `prev` | Hash of the previous entry's canonical JSON (`sha256:...`). `null` for `seq` 1. |
| `actor` | Address that appended the entry. Only the owner, or the PM for `recovery`. |
| `runtime` | Identifier of the process or session that wrote the entry. |

## Rules

- Append only: never edit or delete entries.
- Use addresses, never storage paths.
- Compute `prev` over the canonical JSON of the preceding entry; a broken chain is a governance incident.
- The `sha256:...` values in these templates are placeholders.
