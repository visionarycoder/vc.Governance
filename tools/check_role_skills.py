#!/usr/bin/env python3
"""GOV-05: check the role-skill capability map against the role documents and skill catalog."""
from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

MAP_PATH = Path("templates/authority/role-skill-map.json")
ROLE_DOCS = Path("docs/software-delivery-governance/roles")
# Role kinds are the segments after 'agent/' in the role document addresses; the capability map
# and CapabilityCheck.ResolveKind use the same vocabulary.
REQUIRED_ROLES = {
    "aa", "ceo", "dev", "devops-architect", "devops-developer", "ea", "governance-auditor",
    "po", "pm", "scribe", "security-architect", "sa", "ta", "test-dev",
}


def front_matter(path: Path) -> dict[str, str]:
    """Parse an Obsidian-style front matter block into flat string fields."""
    text = path.read_text(encoding="utf-8-sig")
    if not text.startswith("---"):
        return {}
    parts = text.split("---", 2)
    if len(parts) < 3:
        return {}
    fields: dict[str, str] = {}
    for line in parts[1].splitlines():
        key, separator, value = line.partition(":")
        if separator:
            fields[key.strip()] = value.strip()
    return fields


def resolve_kind(role: str) -> str:
    """Resolve a role address to its role kind (the segment after 'agent/')."""
    address = role[len("agent/"):] if role.startswith("agent/") else role
    return address.split("/")[0]


def check_map(root: Path, catalog: Path | None) -> list[str]:
    """Validate the map shape and role coverage; verify catalog existence when a catalog is given."""
    errors: list[str] = []
    map_path = root / MAP_PATH
    if not map_path.is_file():
        return [f"missing {MAP_PATH.as_posix()}"]
    try:
        capability = json.loads(map_path.read_text(encoding="utf-8"),
                                object_pairs_hook=lambda pairs: _unique(pairs, map_path))
    except ValueError as error:
        return [f"{MAP_PATH.as_posix()}: {error}"]
    if not isinstance(capability, dict) or set(capability) != {"schemaVersion", "baseline", "roles"}:
        return [f"{MAP_PATH.as_posix()}: must carry exactly schemaVersion, baseline, and roles"]
    if capability["schemaVersion"] != 1:
        errors.append(f"{MAP_PATH.as_posix()}: unsupported schemaVersion")
    baseline = capability["baseline"]
    roles = capability["roles"]
    if not isinstance(baseline, list) or not baseline or len(set(baseline)) != len(baseline):
        errors.append(f"{MAP_PATH.as_posix()}: baseline must be a non-empty, duplicate-free array")
        baseline = []
    if not isinstance(roles, dict) or not roles:
        errors.append(f"{MAP_PATH.as_posix()}: roles must be a non-empty object")
        roles = {}
    kinds: set[str] = set()
    for role, skills in roles.items():
        kind = resolve_kind(role)
        if kind in kinds:
            errors.append(f"{MAP_PATH.as_posix()}: duplicate role kind '{kind}'")
        kinds.add(kind)
        if not isinstance(skills, list):
            errors.append(f"{MAP_PATH.as_posix()}: role '{role}' must carry a skill array")
            continue
        if any(not isinstance(skill, str) or not skill.strip() for skill in skills):
            errors.append(f"{MAP_PATH.as_posix()}: role '{role}' skills must be non-empty strings")
            continue
        if len(set(skills)) != len(skills):
            errors.append(f"{MAP_PATH.as_posix()}: role '{role}' repeats a skill")
        if set(skills) & set(baseline):
            errors.append(f"{MAP_PATH.as_posix()}: role '{role}' repeats baseline entries")
    missing = sorted(REQUIRED_ROLES - kinds)
    extra = sorted(kinds - REQUIRED_ROLES)
    if missing:
        errors.append(f"{MAP_PATH.as_posix()}: roles missing: {', '.join(missing)}")
    if extra:
        errors.append(f"{MAP_PATH.as_posix()}: unknown role kinds: {', '.join(extra)}")
    if errors:
        return errors
    if catalog is None:
        print("note: skill existence is checked when a catalog is selected (pass --catalog to enforce)")
        return []
    for skill in sorted(set(baseline) | {s for skills in roles.values() for s in skills}):
        if not (catalog / skill / "SKILL.md").is_file():
            errors.append(f"{MAP_PATH.as_posix()}: cited skill '{skill}' has no SKILL.md in the catalog")
    return errors


def _unique(pairs: list[tuple[str, object]], source: Path) -> dict:
    result: dict = {}
    for key, value in pairs:
        if key in result:
            raise ValueError(f"{source.as_posix()}: duplicate key '{key}'")
        result[key] = value
    return result


def check_role_docs(root: Path) -> list[str]:
    """Every role document must carry an 'agent/' address resolving to a known role kind."""
    errors: list[str] = []
    kinds: set[str] = set()
    for doc in sorted((root / ROLE_DOCS).glob("*.md")):
        address = front_matter(doc).get("address", "")
        if not address.startswith("agent/"):
            errors.append(f"{doc.name}: role document must carry an 'agent/' address")
            continue
        kind = resolve_kind(address)
        if kind in kinds:
            errors.append(f"{doc.name}: duplicate role kind '{kind}'")
        kinds.add(kind)
    missing = sorted(REQUIRED_ROLES - kinds)
    extra = sorted(kinds - REQUIRED_ROLES)
    if missing:
        errors.append(f"{ROLE_DOCS.as_posix()}: role documents missing kinds: {', '.join(missing)}")
    if extra:
        errors.append(f"{ROLE_DOCS.as_posix()}: unknown role kinds: {', '.join(extra)}")
    return errors


def check_doc(root: Path) -> list[str]:
    """The capability map must be documented as authoritative with its enforcement surface."""
    errors: list[str] = []
    doc = root / "docs/software-delivery-governance/authority/role-skill-capabilities.md"
    if not doc.is_file():
        return ["missing docs/software-delivery-governance/authority/role-skill-capabilities.md"]
    text = doc.read_text(encoding="utf-8")
    for term in ("authoritative", "role-skill-map.json", "--capability", "deny"):
        if term not in text:
            errors.append(f"{doc.relative_to(root).as_posix()}: missing required term '{term}'")
    if "```mermaid" not in text:
        errors.append(f"{doc.relative_to(root).as_posix()}: missing a Mermaid diagram")
    return errors


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[1])
    catalog_option = parser.add_mutually_exclusive_group()
    catalog_option.add_argument("--local-only", action="store_true",
                                help="check Governance documents without resolving an external catalog")
    catalog_option.add_argument("--catalog", type=Path, default=None,
                        help="path to the Agentic .agents/skills directory; defaults to the sibling vc.Agentic checkout")
    args = parser.parse_args()
    catalog = args.catalog if args.catalog is not None else args.root.parent / "vc.Agentic" / ".agents" / "skills"
    if args.catalog is not None and not catalog.is_dir():
        print(f"Agentic skill catalog not found at {catalog}", file=sys.stderr)
        return 1
    errors = check_map(args.root, catalog if not args.local_only and catalog.is_dir() else None)
    errors += check_role_docs(args.root)
    errors += check_doc(args.root)
    for error in errors:
        print(error, file=sys.stderr)
    if errors:
        return 1
    print("Role-skill capability checks passed")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
