---
title: Symbolic Agent Protocol v1
address: governance/sap
owner: agent/pm
version: 1.0.0
last_updated: 2026-12-13
---

# Symbolic Agent Protocol v1

SAP.v1 is the compact language for exchanging structured software-delivery requests, facts, results, and diagnostics between agents. The same published definitions supply canonical wire symbols and English names and meanings.

| Concern | Version file | Governs |
| --- | --- | --- |
| Wire language | [SAP.v1](protocol/versions/v1.json) and [grammar](grammar/versions/v1.ebnf) | Envelope, message forms, and lexical rules |
| Software ontology | [ONT.Software.v1](ontology/versions/v1.json) | Stable concept IDs, containment, relation signatures, and execution lifecycle |
| Compact lexicon | [LEX.v1](lexicon/versions/v1.json) | Canonical mapping from a symbol and its grammatical category to a concept ID |
| Diagnostics | [ERR.v1](errors/versions/v1.json) | Stable error codes and their meanings |

Read the [language rules](language.md), [wire examples](examples.md), and [Scribe adoption guide](scribe-adoption.md). The suite's [business ontology](../infrastructure/local-ontology.md) still supplies application-domain meaning under Product Owner ownership.

vc.Governance owns these contracts and version membership. vc.Ifx implements and tests production processing. vc.Agentic supplies orchestration guidance and runtime integration. vc.Framework pins compatible revisions for consuming suites.

Version grammar, ontology, lexicon, and diagnostics independently. Retain each published registry and manifest for decoding historical messages. Keep concept IDs stable across versions. A token keeps its meaning inside its category and lexicon lineage. Introduce a new version for additions or deprecations. Keep the old definition and record the replacement when known. Aliases may be introduced by a later lexicon version and canonical serializers emit the primary token. An extension proposal is reviewable input to governance.

Validate the specification from the repository root with `python3 tools/check_sap.py`. The check validates the published definitions and wire fixtures. Production parsing, reference resolution, capability checks, and scheduling live in the owning runtime.
