---
title: AGENTS (Codex and generic agents)
address: governance/agents-md
owner: agent/pm
version: 1.6.2
last_updated: 2026-12-15
---

# AGENTS (Codex and generic agents)

This repository is the process-only software delivery governance framework. Read [.agents/README.md](.agents/README.md) first; it redirects to the documentation entry points under [docs/](docs/).

These instructions govern maintenance of this repository. For delivery in a consuming suite, resolve [authority and applicable instructions](docs/software-delivery-governance/authority/ownership.md#resolving-instructions) at the adopted revision.

Apply [instruction consistency](docs/software-delivery-governance/work/work-acceptance.md#instruction-consistency) to every maintenance change. Record the candidate revision, the successful CI run and the review of affected instructions before acceptance.

Rules for agents:
- Claude Code and Gemini CLI use the root instruction adapters; Codex has a startup hook. OpenCode loads this file natively. Harness startup hooks point to [.agents/README.md](.agents/README.md).
- All framework Markdown lives in `docs/`; the repository overview is in [README.md](README.md).
- All human-readable content follows the ecosystem [Simplified Technical English writing standard](https://github.com/visionarycoder/vc.Lingua/blob/main/docs/writing-standard.md); ambiguous terms are locked in the [locked-term dictionary](https://github.com/visionarycoder/vc.Lingua/blob/main/docs/locked-terms.md).
- Every Markdown file needs YAML front matter with `title`, `address`, `owner`, `version`, and `last_updated`. Follow the [Markdown authoring standard](docs/implementation-standards/verification-and-delivery/documentation-standards.md#markdown-and-front-matter), including front-matter updates after edits.
- Before finishing, run from the repo root:
  `python3 tools/check_instructions.py`,
  `dotnet run --project tools/governance-validator/GovernanceValidator.csproj -- .` and
  `dotnet run --project tools/link-checker/LinkChecker.csproj -- .`
