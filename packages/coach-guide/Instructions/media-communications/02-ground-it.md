---
lab:
  title: "Ground It"
  module: "Forecast accuracy investigation"
  description: "Add historical evidence and a dependent analytical contribution."
  duration: "35 minutes"
  level: 100
  islab: true
  primarytopics:
    - Microsoft Foundry
    - AI agents
    - Media & Communications
---

# Challenge 2 — Ground It

> ⏱️ **35 minutes** · Challenge 2 of 5 · Difficulty: ●●○ · Path: Low-code + Code-first

**Finish with a historical finding that cites evidence and depends on the earlier variance report.**

## Scenario

Adatum Corporation investigates synthetic entertainment attendance forecast errors.
Build progressive analytical findings for a data scientist to review; never change a forecasting model.
Scope is Media & Communications, `["generic"]`, with no department targeting.

## What you will learn

- Ground interpretation with a bounded source packet.
- Separate observed associations from causal claims.
- Validate a progressive handoff before another agent runs.

## High-level lab steps

1. Build a historical evidence packet from earlier dates only.
1. Add an independently authored dependent analytical contribution.
1. Test citations, sparse history and the original variance response.

## Prerequisites

| Requirement | Evidence |
| --- | --- |
| Challenge 1 | A working variance agent |
| Synthetic source | [Attendance data](../../Allfiles/attendance.json) and the shared contract |

## Goal

Produce a cited historical comparison with sample/control counts and explicit uncertainty.

## Why this matters

The question is what data scientists should investigate, not what an agent can confidently invent.
The target day's result must not leak into its own historical comparison.

## Build on what works

**Starting checkpoint:** Your variance interpretation runs and its report can be inspected.
**Smallest useful increment:** Add bounded historical grounding and one dependent contribution.
**Keep working:** The anchor metrics and original response path retain their meaning.

## Choose your path

**Path A — Foundry portal (low-code)**

### Step 1 — Select trustworthy evidence

Inspect the synthetic fixture and choose how to calculate the contract's comparisons outside the model.
Include stable source IDs, sample/control counts and the investigated date's earlier-only historical window.

### Step 2 — Build a dependent finding

Author another prompt agent that interprets the first validated report alongside the evidence packet.
Test it in the portal with your packet; citations must point to supplied evidence, not invented documents.

### Step 3 — Prove the boundary

Reject an unknown citation or wrong stage before accepting a handoff.
Test the first fixture date and rerun the original anchor; retain the earlier working checkpoint.

<details>
<summary><b>Path B — Foundry SDK (code-first)</b></summary>

Use your project client and DefaultAzureCredential for real responses.
Implement the external handoff validator and pass validated preceding findings to the next versioned agent.
See the [runtime components][runtime]; manual portal copying is not automated coordination proof.

</details>

## Done when

- [ ] The final fixture date uses 729 earlier observations, excluding the target and future rows.
- [ ] The historical report cites supplied IDs and includes sample/control counts.
- [ ] The first fixture date is explicitly insufficient evidence, not a confident pattern.
- [ ] Your original variance response and exact anchor calculations still pass.

## Stuck?

<details><summary>Hint 1 — nudge</summary>Grounding can be a supplied evidence packet, not necessarily search.</details>

<details><summary>Hint 2 — narrower</summary>Compare each exposed condition with its control group.</details>

<details><summary>Hint 3 — answer</summary>Require five earlier observations in each comparison group.</details>

## Stretch goal

Explain a confounder without claiming the planted synthetic relationship proves causation.

## Fallback

Keep the variance agent unchanged and use the final day's bounded source rows to debug your comparisons.
Pass a clearly labelled local test packet forward; live grounded-response credit remains pending until it runs.

## Summary

You have evidence-based historical interpretation and a validated dependency.
Feature hypotheses must still respect forecast-time availability and human authority.

[runtime]: https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/runtime-components
