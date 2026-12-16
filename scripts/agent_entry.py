"""Print the governance entry point for harness session-start hooks."""
import json
import sys

MESSAGE = (
    "vc.Governance entry point: read .agents/README.md first; framework Markdown lives in docs/. "
    "Follow AGENTS.md and run the governance validator and link checker before finishing."
)

if __name__ == "__main__":
    if "--copilot" in sys.argv[1:]:
        print(json.dumps({'additionalContext': MESSAGE}))
    elif "--gemini" in sys.argv[1:]:
        print(json.dumps({"hookSpecificOutput": {"additionalContext": MESSAGE}}))
    else:
        print(MESSAGE)
