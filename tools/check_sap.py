"""Check published SAP fixtures and registry consistency without runtime dependencies."""

from functools import cache
import json
from pathlib import Path
import re
import sys


ROOT = Path(__file__).resolve().parents[1] / "docs/software-delivery-governance/sap"
GRAMMAR_TOKEN = re.compile(r'"(?:\\.|[^"\\])*"|[A-Z][A-Z-]*|[=;|()\[\]{}]')
TERMINALS = {
    "UPPER": "[A-Z]",
    "LOWER": "[a-z]",
    "QUOTE": '"',
    "BACKSLASH": r"\\",
    "STRING-CHAR": r'[^"\\\x00-\x1f\ud800-\udfff]',
}


def require(condition, message):
    if not condition:
        raise ValueError(message)


def unique_object(pairs):
    result = dict(pairs)
    require(len(result) == len(pairs), "duplicate JSON key")
    return result


def load(path):
    path = path.resolve()
    require(path.is_relative_to(ROOT), f"manifest path leaves SAP: {path}")
    return json.loads(path.read_text(encoding="utf-8"), object_pairs_hook=unique_object)


def index(rows, key):
    result = {row[key]: row for row in rows}
    require(len(result) == len(rows), f"duplicate {key}")
    return result


def registry(protocol_path, protocol):
    ontology_path = (protocol_path.parent / protocol["ontology"]).resolve()
    ontology = load(ontology_path)
    lexicon = load(protocol_path.parent / protocol["lexicon"])
    errors = load(protocol_path.parent / protocol["errors"])
    require(lexicon["ontology"] == ontology["id"], "lexicon ontology mismatch")
    require(set(protocol["lexicalTerminals"]) == TERMINALS.keys(), "external grammar terminal mismatch")

    concepts = index(
        [row for path in ontology["concepts"] for row in load(ontology_path.parent / path)], "id")
    require(all(re.fullmatch(r"[a-z]+(?:\.[a-z][a-z-]*)+", key) for key in concepts), "invalid concept ID")
    require(all(row["name"] and row["description"] for row in concepts.values()), "missing concept text")
    categories = {key.split(".")[0] for key in concepts}
    selectors = ontology["selectors"]
    for name, entries in selectors.items():
        require(entries and all(item in categories or item in concepts for item in entries),
                f"invalid ontology selector: {name}")

    lexemes = index(lexicon["entries"], "concept")
    require(lexemes.keys() == concepts.keys(), "lexicon coverage differs from ontology")
    tokens = {}
    for concept, row in lexemes.items():
        category = concept.split(".")[0]
        expected = "subject" if category in selectors["subject"] else category
        require(expected == row["category"], f"invalid category for {concept}")
        token = row["token"]
        require(re.fullmatch(r"[A-Z][A-Z0-9]{1,4}", token), f"invalid token: {token}")
        group = tokens.setdefault(expected, set())
        require(token not in group, f"same-category collision: {expected}/{token}")
        group.add(token)

    for concept, row in concepts.items():
        if concept.startswith("relation."):
            require(row["phrase"] and row["direction"] in ("directed", "symmetric"), f"invalid relation: {concept}")
            for role in ("source", "target"):
                require(row[role] and all(item in categories or item in concepts or item in selectors
                                          for item in row[role]), f"invalid {role} for {concept}")
    pairs = load(ontology_path.parent / ontology["containment"])["pairs"]
    require(len({tuple(pair) for pair in pairs}) == len(pairs), "duplicate containment pair")
    require(all(len(pair) == 2 and all(lexemes[item]["category"] == "subject" for item in pair)
                for pair in pairs), "invalid containment pair")
    require(protocol["taskReferenceConcept"] in lexemes, "unknown task reference concept")
    for name, graph in load(ontology_path.parent / ontology["workflow"]).items():
        terminal, edges = set(graph["terminal"]), graph["transitions"]
        states = set(edges) | terminal
        require(graph["initial"] in edges and not terminal.intersection(edges), f"invalid lifecycle for {name}")
        require(all(state in concepts and state.startswith("state.") for state in states), f"unknown state for {name}")
        require(all(len(set(targets)) == len(targets) and set(targets) <= states
                    for targets in edges.values()), f"invalid transition for {name}")

    error_codes = set(index(errors["entries"], "code"))
    require(all(re.fullmatch(r"E[1-7]\d{2}", code) and code[1] in errors["ranges"] for code in error_codes),
            "invalid error code")
    require(all(row["name"] and row["description"] for row in errors["entries"]), "missing error text")
    tokens["error-registry"] = error_codes
    actions = {lexemes[key]["token"]: row["operands"] for key, row in concepts.items() if key.startswith("action.")}
    require(set(actions.values()) == {1, 2}, "invalid SAP.v1 action arity")
    require(all(row["valueKind"] in ("unsigned-integer", "registered-value")
                for key, row in concepts.items() if key.startswith("constraint.")), "invalid constraint value kind")
    return concepts, tokens, lexemes[protocol["taskReferenceConcept"]]["token"], actions


def definitions(grammar):
    parts = GRAMMAR_TOKEN.findall(grammar)
    require("".join(parts) == re.sub(r'\s+|("(?:\\.|[^"\\])*")', lambda match: match[1] or "", grammar),
            "invalid EBNF notation")
    rules = {}
    offset = 0
    while offset < len(parts):
        name = parts[offset]
        require(re.fullmatch(r"[A-Z][A-Z-]*", name) and name not in rules and parts[offset + 1] == "=",
                f"invalid or duplicate EBNF rule: {name}")
        end = offset + 2
        while parts[end] != ";":
            end += 1
        rules[name] = parts[offset + 2:end]
        offset = end + 1
    return rules


def compile_grammar(rules, bindings, task_token=None, actions=None):
    """Expand this nonrecursive EBNF into a fixture recognizer."""
    ends = {"(": (")", ""), "[": ("]", "?"), "{": ("}", "*")}

    @cache
    def rule(name):
        if name in bindings:
            return bindings[name]
        if name in TERMINALS:
            return TERMINALS[name]
        if name == "TASK-REFERENCE" and task_token is not None:
            return "(?:" + rule("ADDRESS-SEGMENT") + r"/)*" + re.escape(task_token) + "#" + rule("ID")
        if name == "OPERATION-EXPRESSION" and actions is not None:
            branches = []
            for arity in (1, 2):
                allowed = "|".join(sorted(token for token, operands in actions.items() if operands == arity))
                branches.append("(?:" + allowed + ")" + (rule("SP") + rule("REFERENCE")) * arity)
            options = [rule("SP") + rule(part) for part in ("CONSTRAINTS", "RESULT", "ATTRIBUTES")]
            return "(?:" + "|".join(branches) + ")" + "".join("(?:" + option + ")?" for option in options)
        require(name in rules, f"undefined EBNF rule: {name}")
        items = iter(rules[name])

        def expression(stop=None):
            result = []
            for item in items:
                if item == stop:
                    return "".join(result)
                if item in ends:
                    closed, repeat = ends[item]
                    result.append("(?:" + expression(closed) + ")" + repeat)
                elif item == "|":
                    result.append(item)
                elif item.startswith('"'):
                    result.append(re.escape(json.loads(item)))
                else:
                    result.append(rule(item))
            require(stop is None, f"missing {stop} in {name}")
            return "".join(result)

        return "(?:" + expression() + ")"

    for name in rules:
        rule(name)
    return re.compile(rule("MESSAGE"))


def main():
    version = ROOT / "protocol/versions/v1.json"
    protocol = load(version)
    concepts, tokens, task_token, actions = registry(version, protocol)
    grammar = (version.parent / protocol["grammar"]).resolve()
    require(grammar.is_relative_to(ROOT), "grammar path leaves SAP")
    rules = definitions(grammar.read_text(encoding="utf-8"))
    syntax = compile_grammar(rules, {})
    bindings = {name: "(?:" + "|".join(sorted(tokens[category])) + ")"
                for name, category in protocol["bindings"].items()}
    require(bindings.keys() <= rules.keys(), "grammar binding refers to an undefined rule")
    vocabulary = compile_grammar(rules, bindings, task_token, actions)
    examples = re.findall(r"^\x60{3}text\n(SAP[^\n]*)\n\x60{3}$",
                          (ROOT / "examples.md").read_text(encoding="utf-8"), flags=re.MULTILINE)
    message_types = {"DECL", "REQ", "REP", "ERR", "FIX", "DLT", "NEG", "ACK", "NAK", "EXT"}
    require({message.split(":", 1)[1].split(" ", 1)[0] for message in examples} == message_types,
            "missing wire example for a message type")
    for message in examples:
        require(syntax.fullmatch(message) and vocabulary.fullmatch(message), f"invalid fixture: {message}")
    envelope = "SAP.v1 @a<<b#m:"
    for body in ("REQ  VAL SPEC#auth", "ACK VAL SPEC#auth", "DLT SPEC#auth v01 => v2",
                 "REQ GEN COMP#auth [LANG=C#]", "DECL TASK#validate ARW ACT"):
        require(not syntax.fullmatch(envelope + body), f"accepted malformed fixture: {body}")
    for body in ("REQ ZZZ SPEC#auth", "REQ VAL ACT#auth", "REQ SPEC#auth", "REQ CMP SPEC#a",
                 "REQ VAL SPEC#a SPEC#b",
                 "DECL WKFL#auth/TASK#a/ATMP#1 := VAL SPEC#auth", "NAK #m E999"):
        require(syntax.fullmatch(envelope + body) and not vocabulary.fullmatch(envelope + body),
                f"failed to distinguish syntax from vocabulary: {body}")
    print(f"Validated {len(concepts)} concepts and {len(examples)} SAP wire examples.")


if __name__ == "__main__":
    try:
        main()
    except (KeyError, OSError, ValueError, IndexError, RuntimeError, re.error) as error:
        print(f"SAP specification error: {error}", file=sys.stderr)
        raise SystemExit(1)
