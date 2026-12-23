---
lab:
  title: "Build the MVP"
  module: "Forecast accuracy investigation"
  description: "Create a useful variance-analysis agent before adding historical evidence."
  duration: "30 minutes"
  level: 100
  islab: true
  primarytopics:
    - Microsoft Foundry
    - AI agents
    - Media & Communications
---

# Challenge 1 — Build the MVP

> ⏱️ **30 minutes** · Challenge 1 of 5 · Difficulty: ●○○ · Path: Low-code + Code-first

**Finish with a real agent explaining the attendance variance and its analytical limits.**

## Scenario

Adatum Corporation investigates synthetic entertainment attendance forecast errors.
Build progressive analytical findings for a data scientist to review; never change a forecasting model.
Scope is Media & Communications, `["generic"]`, with no department targeting.

## What you will learn

- Author one bounded analytical responsibility.
- Keep authoritative arithmetic outside model reasoning.
- Capture versioned response evidence.

## High-level lab steps

1. Reach a useful prompt-agent response within the first 15 minutes.
1. Add precise output and numerical boundaries.
1. Repeat the inference checkpoint and a denominator test.

## Prerequisites

| Requirement | Evidence |
| --- | --- |
| Challenge 0 | Real identity-authenticated model response |
| Portable analytical requirements | [Investigation contract](../../Allfiles/investigation-contract.md) |

## Goal

Explain +8,000 and +17.8% forecast-relative variance without inventing why it happened.

## Why this matters

A useful first response beats a complex pipeline that never runs.
Different error denominators must not be presented as interchangeable.

## Build on what works

**Starting checkpoint:** A real model request works in your team's environment.
**Smallest useful increment:** Add an independently authored variance interpretation agent.
**Keep working:** Your original short model request still succeeds with the same identity.

## Choose your path

**Path A — Foundry portal (low-code)**

### Step 1 — Ship a useful response

Create your first prompt agent and define its analytical boundary in your own words.
Within 15 minutes, ask it to interpret forecast 45,000, actual 53,000 and externally calculated metrics.

### Step 2 — Make the report checkable

Use the shared report contract and stable evidence IDs.
Separate forecast-relative variance from actual-relative error; state the inclusive two-part threshold.

### Step 3 — Retest the original checkpoint

Save the actual response ID, agent version and input.
Check a zero/missing denominator case and confirm the agent does not claim a causal explanation.

<details>
<summary><b>Path B — Foundry SDK (code-first)</b></summary>

Use the [documented project client][runtime] and DefaultAzureCredential to create your own named agent version.
Invoke it with the same synthetic packet; preserve the real service response ID and validate the report contract.
Keep deployment configuration outside source and never substitute a test adapter for the live response.

</details>

## Done when

- [ ] A real agent response exists before instruction polishing begins.
- [ ] The anchor reports +8,000, +17.8% forecast-relative and 15.1% actual-relative APE distinctly.
- [ ] Missing actuals or a zero forecast produce an explicit invalid-input result.
- [ ] Challenge 0's identity-authenticated model request still succeeds.

## Stuck?

<details><summary>Hint 1 — nudge</summary>Give the agent metrics, not responsibility for arithmetic.</details>

<details><summary>Hint 2 — narrower</summary>Check both threshold conditions before display rounding.</details>

<details><summary>Hint 3 — answer</summary>Compare forecast 20,000 against actual 22,000 and 21,999.</details>

## Stretch goal

Show why the actual-relative percentage differs without calling either denominator universally correct.

## Fallback

Retain your working model request and simplify the agent to one bounded interpretation.
Use the synthetic anchor for the next challenge while repairing the live agent.
Label it replay data, not a response.

## Summary

You have a useful variance agent with evidence and numerical boundaries.
Historical explanations remain unproven until the next increment.

[runtime]: https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/runtime-components
