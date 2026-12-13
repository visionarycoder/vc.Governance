#!/usr/bin/env python3
"""GOV-05: check the finding #44 governance rules against a consuming suite.

The governance repository states the ontology, IFX-decomposition, and Access-ownership rules;
this check applies the mechanically decidable subset to a suite target so the rules are enforced
against consuming applications, not only within the governance repository.
"""
from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import Path


def check_suite(suite: Path) -> list[str]:
    """Validate the suite-side #44 rules that are decidable from the tree alone."""
    errors: list[str] = []

    # Rule 1: a suite must publish its business ontology once it has business content.
    ontology = suite / "docs/business/ontology.md"
    domain_dir = suite / "docs/business/ontologies"
    published = ontology.is_file() or (domain_dir.is_dir() and any(domain_dir.glob("*.md")))
    if not published:
        errors.append("suite publishes no business ontology (docs/business/ontology.md or docs/business/ontologies/<domain>.md)")
    else:
        target = ontology if ontology.is_file() else sorted(domain_dir.glob("*.md"))[0]
        text = target.read_text(encoding="utf-8", errors="replace")
        if not re.search(r"^status:\s*(draft|approved)\s*$", text, re.M):
            errors.append(f"{target.name}: ontology must declare a status (draft or approved)")
        if not re.search(r"^owner:\s*agent/po\s*$", text, re.M):
            errors.append(f"{target.name}: ontology must be owned by agent/po")

    # Rule 2: technical decomposition lands in suite-local Ifx projects under src/ifx/.
    ifx_root = suite / "src/ifx"
    if ifx_root.is_dir():
        projects = list(ifx_root.rglob("*.csproj"))
        if not projects:
            errors.append("src/ifx/ exists but declares no Ifx project")
        for project in projects:
            text = project.read_text(encoding="utf-8", errors="replace")
            if "vc.Ifx" not in text:
                errors.append(f"{project.name}: suite-local Ifx project must reference the universal vc.Ifx library")

    # Rule 3: Access ownership of stores is declared in the suite's data-access standards.
    data_standards = suite / "docs/implementation-standards/data-and-security/data-access-standards.md"
    if data_standards.is_file():
        text = data_standards.read_text(encoding="utf-8", errors="replace")
        if not re.search(r"Access[^\n]*owns", text, re.I):
            errors.append("data-access-standards.md must state that Access owns query and storage volatility")
    return errors


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--suite", type=Path, required=True, help="root of the consuming suite to check")
    args = parser.parse_args()
    if not args.suite.is_dir():
        print(f"suite root not found: {args.suite}", file=sys.stderr)
        return 1
    errors = check_suite(args.suite)
    for error in errors:
        print(error, file=sys.stderr)
    if errors:
        return 1
    print("Suite #44 rule checks passed")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())