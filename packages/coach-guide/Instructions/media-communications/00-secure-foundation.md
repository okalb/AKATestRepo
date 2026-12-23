---
lab:
  title: "Secure Foundation"
  module: "Forecast accuracy investigation"
  description: "Establish isolated keyless access and prove a real model request."
  duration: "25 minutes"
  level: 100
  islab: true
  primarytopics:
    - Microsoft Foundry
    - AI agents
    - Media & Communications
---

# Challenge 0 — Secure Foundation

> ⏱️ **25 minutes** · Challenge 0 of 5 · Difficulty: ●○○ · Path: Low-code + Code-first

**Finish with a real, authorized model response in your team's isolated environment.**

## Scenario

Adatum Corporation investigates synthetic entertainment attendance forecast errors.
Build progressive analytical findings for a data scientist to review; never change a forecasting model.
Scope is Media & Communications, `["generic"]`, with no department targeting.

## What you will learn

- Separate Azure identity from sample-application sign-in.
- Establish least-privilege team access.
- Distinguish real inference from a local status check.

## High-level lab steps

1. Verify the isolated starting boundary.
1. Choose and create the required agent-building foundation.
1. Save a successful keyless model request and a denied-access check.

## Prerequisites

| Requirement | Evidence |
| --- | --- |
| Operator-provided team scope and reviewed budget | Team resource-group read succeeds |
| Synthetic downloads | [Lab files](../../Allfiles/README.md) are readable |

## Goal

Prove one model response without a pasted key or access to another team's resources.

## Why this matters

An attendance investigation is useful only when its evidence and access boundary are trustworthy.

## Build on what works

**Starting checkpoint:** Only an isolated resource group and local synthetic files exist; no app or agent is configured.
**Smallest useful increment:** Create the foundation needed for one authenticated model request.
**Keep working:** The local fixture remains readable and your resource scope remains unchanged.

## Choose your path

**Path A — Foundry portal (low-code)**

### Step 1 — Verify your boundary

Inspect your assigned scope and the starter's `not-configured` status.
Ask the event operator about denied bootstrap permissions; never borrow privileged access.

### Step 2 — Establish model access

Use the [Foundry portal][portal] to create the foundation your team needs within its reviewed scope.
Choose an available, operator-reviewed model and region; use identity/RBAC, not a temporary key.

### Step 3 — Capture proof

Run a short synthetic prompt and retain the response identifier privately.
Prove unauthorized access is denied and recheck that only your assigned environment changed.

<details>
<summary><b>Path B — Foundry SDK (code-first)</b></summary>

Follow the [runtime client prerequisites][runtime] with DefaultAzureCredential and destination configuration.
Create your own foundation, obtain one real model response and retain the same evidence as the portal route.
Never commit resolved endpoints, identity values or access tokens.

</details>

## Done when

- [ ] One real model request succeeds with a retained response identifier.
- [ ] Your selected region/model has operator-reviewed destination eligibility.
- [ ] An unauthorized scope operation is denied without broadening access.
- [ ] The fixture still has 730 records and no resources were borrowed from another team.

## Stuck?

<details><summary>Hint 1 — nudge</summary>Separate resource permissions from model quota.</details>

<details><summary>Hint 2 — narrower</summary>Check the actual project and model deployment your identity uses.</details>

<details><summary>Hint 3 — answer</summary>Ask the operator to repair only the denied scoped grant.</details>

## Stretch goal

Explain which runtime permissions differ from resource administration.

## Fallback

Keep the local fixture and contract work moving while the operator repairs your isolated foundation.
Draft the next challenge's instructions offline, but mark live inference pending; no substitute response earns a pass.

## Summary

You have a real inference checkpoint and a scoped identity boundary.
The next challenge turns that request into a useful analytical agent.

[portal]: https://ai.azure.com/
[runtime]: https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/runtime-components
