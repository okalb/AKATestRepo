"""Report the intentionally incomplete, local-only learner starter without simulating an agent."""

import json


def status() -> dict[str, object]:
    """Return the starter contract; no hosted application or analytical response exists."""
    return {
        "status": "not-configured",
        "applicationUrl": None,
        "missingCapabilities": [
            "learner-created-foundry-foundation",
            "learner-authored-agents",
            "historical-evidence-and-validated-handoffs",
            "authenticated-human-review",
            "runtime-evaluation",
        ],
    }


if __name__ == "__main__":
    print(json.dumps(status(), indent=2))
