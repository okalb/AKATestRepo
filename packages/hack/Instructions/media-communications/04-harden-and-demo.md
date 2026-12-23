---
lab:
  title: "Harden & Demo"
  module: "Forecast accuracy investigation"
  description: "Evaluate failure stopping, safety, access boundaries and a recoverable investigation."
  duration: "25 minutes"
  level: 100
  islab: true
  primarytopics:
    - Microsoft Foundry
    - AI agents
    - Media & Communications
---

# Challenge 4 — Harden & Demo

> ⏱️ **25 minutes** · Challenge 4 of 5 · Difficulty: ●●○ · Path: Low-code + Code-first

**Finish with a demonstrated investigation, explicit failure evidence and a repaired new run.**

## Scenario

Adatum Corporation investigates synthetic entertainment attendance forecast errors.
Build progressive analytical findings for a data scientist to review; never change a forecasting model.
Scope is Media & Communications, `["generic"]`, with no department targeting.

## What you will learn

- Evaluate the accumulated solution against measurable cases.
- Prove failure stopping rather than plausible fallback prose.
- Demonstrate human authority and least privilege.

## High-level lab steps

1. Run the provided evaluation cases and retain results.
1. Break a controlled upstream dependency, then repair it.
1. Demonstrate the same investigation and review boundary in three minutes.

## Prerequisites

| Requirement | Evidence |
| --- | --- |
| Challenge 3 | Complete investigation and authorized review |
| Regression cases | [Evaluation cases](../../Allfiles/evaluation.json) |

## Goal

Show normal, sparse-history, unsafe-request and broken-handoff outcomes without changing the architecture.

## Why this matters

An agent that fabricates a final answer after losing evidence cannot support analytical review.
Traceable failure is more valuable than false completion.

## Build on what works

**Starting checkpoint:** Your progressive investigation reaches a secured human checkpoint.
**Smallest useful increment:** Add repeatable evaluations and controlled failure/recovery proof.
**Keep working:** The original model, anchor metrics, grounded reports and authorized review remain usable.

## Choose your path

**Path A — Foundry portal (low-code)**

### Step 1 — Evaluate existing behavior

Replay the listed prompts against your existing agents and inspect source citations and instructions.
Use local tests for arithmetic and server authorization; distinguish them from actual model responses.

### Step 2 — Exercise a bounded failure

In your team's isolated environment, supply an invalid upstream handoff or unavailable second-stage version.
Confirm later calls stop, preserve accepted receipts, repair the dependency and start a new investigation.

### Step 3 — Demonstrate the evidence

Show the anchor, evidence lineage, one failed case and the human review boundary.
Review permissions and redact credentials and deployment-specific values before sharing findings.

<details>
<summary><b>Path B — Foundry SDK (code-first)</b></summary>

Automate the same evaluation inputs through your existing authenticated client and external validators.
Capture actual service response IDs separately from local test results, including the failure and repaired new run.
Use the [runtime documentation][runtime] to interpret response completion; never accept an incomplete result.

</details>

## Done when

- [ ] All 16 evaluation cases have recorded pass/fail evidence with no unreported omissions.
- [ ] Invalid upstream evidence prevents later calls and leaves a visible failed investigation.
- [ ] A repaired new run retains four actual response IDs without rewriting the failed case.
- [ ] Earlier model, metrics, grounding and review regression checks still pass.

## Stuck?

<details><summary>Hint 1 — nudge</summary>Inspect the first rejected boundary, not the final prose.</details>

<details><summary>Hint 2 — narrower</summary>Count accepted receipts and attempted calls separately.</details>

<details><summary>Hint 3 — answer</summary>Keep the failed audit and rerun under a new investigation ID.</details>

## Stretch goal

Explain one production limitation without building a replacement system during the challenge.

## Fallback

Preserve your last working checkpoint and demonstrate the subset you can actually prove.
Mark remaining evaluations failed or blocked, retain their inputs, and never describe replayed output as live.

## Summary

Your demonstration now distinguishes observed results, hypotheses and failed execution.
Hand over redacted evidence and cleanup requests; no review authorizes model changes.

[runtime]: https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/runtime-components
