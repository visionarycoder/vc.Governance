"""Check instruction invariants against the live tables and canonical documents."""
import json
from pathlib import Path
import re
import sys
from xml.etree import ElementTree

import check_purity

root = Path(__file__).resolve().parents[1]
docs = root / "docs"
gov = docs / "software-delivery-governance"
errors = []


def check(condition, path, message):
    if not condition:
        errors.append(f"{path.relative_to(root)}: {message}")


def read(path):
    return path.read_text(encoding="utf-8-sig")


def section(path, heading):
    match = re.search(rf"(?ms)^## {re.escape(heading)}[ \t]*\n(.*?)(?=^#{{1,2}}[ \t]|\Z)", read(path))
    return match[1] if match else ""


table = json.loads(read(root / "templates/project-delivery/transitions.json"))
lifecycle = gov / "work/work-lifecycle.md"
baseline = re.search(r"Baseline lifecycle: `([^`]+)`", read(lifecycle))
states = ["Absent"] + (baseline[1].split(" -> ") if baseline else [])
edges = [(row["from"], row["to"]) for row in table]
expected = set(zip(states, states[1:])) | {(s, "Blocked") for s in states[1:]} | {("Blocked", "Defined")}
check(len(edges) == len(expected) and set(edges) == expected, lifecycle,
      "Documented lifecycle and executable transitions disagree")
onboarding = docs / "ONBOARDING.md"
cases = re.findall(r"^\| (Q\d+) \|", read(onboarding), re.M)
check(len(cases) >= 54 and cases == [f"Q{i:02}" for i in range(1, len(cases)+1)],
      onboarding, "Missing or reordered qualification cases")
check(f"and {len(cases)} qualification cases." in read(onboarding), onboarding, "Stale qualification count")
adoption = gov / "workflows/framework-adoption.md"
startup = json.loads(read(root / "templates/project-delivery/delivery.json"))["startup"]
for field in startup:
    check(f"`{field}`" in read(adoption), adoption, f"Unmapped startup receipt: {field}")
version = read(root / "VERSION.md").split("# VERSION\n", 1)[1].strip().splitlines()[0]
for path in [root / "README.md", root / "VERSION.md"]:
    check(f"version: {version}\n" in read(path), path, "Repository version mismatch")
check(f"**Current version: {version}**" in read(root / "README.md"), root / "README.md", "Stale version")
validator_project = root / "tools/governance-validator/GovernanceValidator.csproj"
check(ElementTree.parse(validator_project).findtext("./PropertyGroup/PackageVersion") == version,
      validator_project, "Validator package version differs from VERSION.md")

# Check the coordinated runtime contract is linked from adoption and acceptance.
runtime = gov / "infrastructure/durable-context-and-rehydration.md"
for term in ("## Agent runtime directory", "## Shared events and local state",
             "## Multi-human coordination", ".agentic/local/", "last-write-wins"):
    check(term in read(runtime), runtime, f"Missing runtime contract: {term}")
for path in (onboarding, gov / "infrastructure/address-resolution.md",
             gov / "artifacts/status-records.md", gov / "roles/ceo.md"):
    check("durable-context-and-rehydration.md#" in read(path), path, "Missing runtime contract reference")

# Check the ownership table and concrete workflow handoffs independently.
rules = {
    "authority/ownership.md": [
        r"\| Shared environment resources[^\n]+\| Infrastructure AA \| Infrastructure Developer \|",
        r"\| Deployment,[^\n]+\| DevOps Architect \| DevOps Developer",
        r"\| Verification design[^\n]+\| TA [^\n]+\| Independent Test Developer",
        r"\| Product behavior[^\n]+\| PO ",
        r"\| Suite Markdown[^\n]+\| Scribe ",
    ],
    "workflows/requirement-change.md": [
        r"\bStakeholders and agents may submit\b",
        r"\bPM records the proposal and routes it to the accountable owner\b",
        r"\bAfter product handoff, the PO decides\b",
        r"\bowner records the disposition and rationale against the exact proposed revision\b",
        r"\bPM issues a separate implementation assignment\b",
    ],
    "workflows/project-delivery.md": [
        r"Infrastructure Developer provisions", r"PO records each required journey",
        r"\| `ready` \| [^\n]+execute, review and close `planning`",
        r"\| `planned` \| Assign and execute contract, service, implementation, verification",
    ],
    "workflows/verification.md": [r"TA specifies test environment requirements", r"Infrastructure Developer provisions"],
    "workflows/release.md": [r"Infrastructure AA", r"Database Architect", r"PO journey acceptance"],
}
for name, patterns in rules.items():
    for pattern in patterns:
        check(re.search(pattern, read(gov / name)), gov / name, f"Review missing ownership rule {pattern}")

# Keep the business ownership rule and the review paths tied to their canonical sources.
architecture = docs / "implementation-standards/architecture"
boundaries = architecture / "architecture-and-vbd-boundaries.md"
contracts = architecture / "contracts-and-public-surface.md"
system_design = docs / "the-method/system-design"
reuse = gov / "workflows/ifx-reuse-escalation.md"
check("## IFX scope" in read(boundaries)
      and "domain-neutral technical capabilities" in read(boundaries), boundaries,
      "Missing the domain-neutral IFX scope")
check("one owning component" in read(contracts)
      and "Suite-global business contract assemblies" in read(contracts), contracts,
      "Missing the component ownership rule for business contracts and objects")
for path in (boundaries, system_design / "decomposition.md", system_design / "design-validation.md"):
    check("contracts-and-public-surface.md#rules" in read(path), path,
          "Missing the component ownership reference")
for path in (reuse, system_design / "decomposition.md"):
    check("architecture-and-vbd-boundaries.md#ifx-scope" in read(path), path,
          "Missing the IFX scope check")
check("conflicting placement or sharing directives" in read(system_design / "design-validation.md"),
      system_design / "design-validation.md", "Missing design review for input placement conflicts")

local_ontology = gov / "infrastructure/local-ontology.md"
project_ontology = docs / "the-method/ontology.md"
check("defines business terms, relationships, and approved business aliases" in read(local_ontology)
      and "component identities, and their historical names or aliases in System Design" in read(local_ontology)
      and "Record component placement, contract ownership and project layout in System Design" in
      section(project_ontology, "Purpose"), local_ontology,
      "Local and Project Ontology must agree on keeping architecture placement in design records")

structure = system_design / "structure.md"
check("single owner" in section(structure, "Boundary type inventory"), structure,
      "Missing the boundary type inventory and ownership rule")
design_validation = system_design / "design-validation.md"
check("Reconcile the [boundary type inventory](structure.md#boundary-type-inventory)" in
      section(design_validation, "Validate"), design_validation,
      "Missing the boundary type inventory reconciliation in System Design review")
detailed_design = docs / "the-method/application-design/detailed-design.md"
check(re.search(r"Trace exact public .* types to the \[boundary type inventory\]"
                r"\(\.\./system-design/structure\.md#boundary-type-inventory\)",
                section(detailed_design, "AA instructions")), detailed_design,
      "Missing public type traces in Detailed Design instructions")
check("reconciles public types and project references with the approved ownership and interactions" in
      section(detailed_design, "SA conformance gate"), detailed_design,
      "Missing ownership reconciliation in Detailed Design conformance review")
documentation = docs / "implementation-standards/verification-and-delivery/documentation-standards.md"
markdown_rules = section(documentation, "Markdown and front matter")
check("Obsidian-compatible markup" in markdown_rules and "update the document version and last-updated date" in markdown_rules,
      documentation, "Missing Markdown authoring or metadata-refresh rule")
activity_diagrams = section(documentation, "Activity diagrams")
check("every activity diagram as a fenced `mermaid` flowchart" in activity_diagrams
      and "```mermaid\nflowchart" in activity_diagrams, documentation,
      "Missing Mermaid activity diagram rule or example")
system_design_method = system_design / "system-design.md"
diagramming = section(system_design_method, "Diagramming")
check("fenced `mermaid` diagram in every System Design" in diagramming, system_design_method,
      "Missing the System Design Mermaid requirement")
check("Review the [required System Design Mermaid diagrams](system-design.md#diagramming)" in
      section(design_validation, "Validate"), design_validation, "Missing System Design diagram review")

reset = section(adoption, "Authorized development reset")
check("Revoke affected executions" in reset, adoption,
      "Missing execution revocation in the development reset")
check("complete qualification](../validation/integration-requirements.md#qualification-evidence)" in reset
      and "record fresh readiness before dispatching work" in reset, adoption,
      "Missing requalification and readiness in the development reset")

acceptance = gov / "work/work-acceptance.md"
check("## Instruction consistency" in read(acceptance), acceptance, "Missing acceptance criterion")
check("work-acceptance.md#instruction-consistency" in read(root / "AGENTS.md"),
      root / "AGENTS.md", "Missing instruction acceptance link")

conflicts = re.compile(
    r"\bDevOps(?: Architect| Developer)? (?:provisions?\b|provides shared execution capacity|owns (?:shared compute|provisioning))"
    r"|\bTA owns the test environment definition|\bSA approves (?:its own|the) System Design"
    r"|\bproduction developers? (?:write|create|modify|implement|author)s? (?:their own |unit )?tests"
    r"|\b(?:resume|restore) the (?:revoked|suspended) execution\b"
    r"|generalized, consolidated code so components avoid duplication"
    r"|genuinely shared contracts and foundations at the project root", re.I)
entrypoints = [root / name for name in ("AGENTS.md", "CLAUDE.md", "GEMINI.md", "README.md",
                                       ".agents/README.md", ".github/copilot-instructions.md")]
for path in [*entrypoints, *docs.rglob("*.md")]:
    body = re.sub(r"(?ms)^```.*?^```", "", read(path))
    for n, line in enumerate(body.splitlines(), 1):
        if conflicts.search(line):
            check(False, path, f"Review conflicting instruction at line {n}: {line.strip()}")
        for link in re.findall(r"\]\(([^\s()]+)\)", line):
            target = link.split("#")[0]
            if target and ":" not in target:
                check((path.parent / target).exists(), path, f"Broken reference at line {n}: {link}")

# Purity (invariant I-38): the framework is stand-alone — no project-instance
# references, machine-specific paths, or denylisted third-party names.
for message in check_purity.scan(root):
    errors.append(message)

if errors:
    sys.exit("\n".join(errors))
print(f"Instruction checks passed for {len(edges)} transitions and {len(cases)} qualification cases.")
