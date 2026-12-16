---
title: Agent Entry Point
address: governance/agents
owner: agent/pm
version: 1.5.0
last_updated: 2026-11-24
---

# Agent Entry Point

All governance framework documentation lives in [`docs/`](../docs/). Start here:

1. [Software Delivery Governance](../docs/software-delivery-governance/software-delivery-governance.md) – roles, authority, artifacts, workflows, validation.
2. [ONBOARDING](../docs/ONBOARDING.md) – setup and contributor workflow.
3. [The Method](../docs/the-method/) – project-design method.
4. [Implementation Standards](../docs/implementation-standards/implementation-standards.md) – engineering standards.

## Harness entry points

| Harness | Entry point |
| --- | --- |
| Codex | [AGENTS.md](../AGENTS.md) and [Codex SessionStart hook](../.codex/hooks.json) |
| Claude Code | [Claude instructions](../CLAUDE.md) and [Claude SessionStart hook](../.claude/settings.json) |
| GitHub Copilot | [Copilot instructions](../.github/copilot-instructions.md) and [startup hook](../.github/hooks/entry.json) |
| Gemini CLI | [Gemini instructions](../GEMINI.md) and [Gemini SessionStart hook](../.gemini/settings.json) |
| OpenCode | [AGENTS.md](../AGENTS.md), loaded natively |

Repository overview: [README](../README.md).
