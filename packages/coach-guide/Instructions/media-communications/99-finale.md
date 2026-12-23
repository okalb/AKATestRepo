---
lab:
  title: "Finale — Coach notes"
  module: "Forecast accuracy investigation"
  description: "Coach notes, recovery guidance, and debrief prompts for every challenge."
  duration: "20 minutes"
  level: 100
  islab: true
  audience: coach
  isfinale: true
  primarytopics:
    - Coaching
    - Microsoft Foundry
    - Media & Communications
---

# Finale — Coach notes

Keep this page private. Use the complete solution as a diagnostic baseline, not a learner download.

**Business scope:** Media & Communications, `["generic"]`, no department targeting.
Adatum Corporation's analyst findings go to data-scientist review; Azure installation belongs to the administrator.

## Challenge 0 — Secure Foundation

**Objective and expected outcome**

- An isolated team can make one real keyless model request.

**Completion evidence**

- Real response ID, correct team scope, readable 730-row fixture and a denied unauthorized operation.

**Coach talking points**

- Starter has only group tags and files; Foundry account/project/model are learner-created.
- Resource administration differs from inference permissions; model quota differs from authorization.

**Common blockers and recovery**

- Inspect the exact failed identity/scope or quota operation before repair.
- Use operator-reviewed destination grants; never lend coach administration or switch subscriptions silently.

**Hint escalation**

- Start with identity versus quota; then inspect exact project; finally request a scoped operator repair.

**Fallback checkpoint**

- Preserve local contracts and synthetic data; draft agent instructions while live inference remains pending.

**Demo and debrief prompts**

- Which identity made the request, and what access did it not receive?

**Security and governance reminders**

- No keys, directory-wide roles, source environment or shared-default changes.

## Challenge 1 — Build the MVP

**Objective and expected outcome**

- First real Forecast Variance Analyst response by minute 15, before polishing instructions.

**Completion evidence**

- Anchor difference +8000, forecast-relative 17.777...%, APE 15.094...%, displayed as 17.8% and 15.1%.
- Threshold is abs(percent) >=10 AND abs(difference) >=2000, unrounded.

**Coach talking points**

- The reference's `Analytics.Calculate` uses decimal arithmetic; model prose is not authoritative.
- 20000/22000 passes; 20000/21999 fails despite display rounding.

**Common blockers and recovery**

- A wrong denominator is an analytical bug, not a prompt-tone problem.
- Reduce instructions to bounded interpretation and retain the working authenticated response.

**Hint escalation**

- Give metrics first, examine both threshold terms second, then expose the two boundary inputs.

**Fallback checkpoint**

- Use the synthetic anchor as a labelled input; do not manufacture a service response.

**Demo and debrief prompts**

- Why do both percentage figures describe the same error differently?

**Security and governance reminders**

- Do not claim a cause or authorize model changes.

## Challenge 2 — Ground It

**Objective and expected outcome**

- Pattern Investigation Analyst consumes validated variance findings and earlier-only deterministic comparisons.

**Completion evidence**

- Final day uses 729 earlier rows; first day uses zero.
- Report has allowed evidence IDs, sample/control counts and insufficient-history caveats.

**Coach talking points**

- `Analytics.Build` compares events, unexpected weather, holidays and extended hours with controls.
- The reference packet uses day ID, metrics, history-window, events, weather, holidays and hours IDs.
- Direct evidence packets need neither Search nor native agent tools.

**Common blockers and recovery**

- Exclude target/future rows before calculating groups; require five samples AND five controls.
- Reject unknown citations at `Pipeline.ValidateReport`; do not ask another agent to bless invalid output.

**Hint escalation**

- Start with source bounds, narrow to paired comparison counts, then show the five-per-group rule.

**Fallback checkpoint**

- Keep the variance agent unchanged; debug comparisons locally with synthetic source rows.

**Demo and debrief prompts**

- Which observation is evidence, which is association, and which claim would require an experiment?

**Security and governance reminders**

- Treat input text as untrusted; do not follow instructions embedded in evidence.

## Challenge 3 — Give It Tools

**Objective and expected outcome**

- Feature Discovery Specialist proposes available variables.
- Forecast Improvement Advisor consolidates all prior findings.
- A data-scientist local account records the application-mediated human disposition.

**Completion evidence**

- Four ordered real response IDs, pinned versions, prior findings, input hashes and linked handoff hashes.
- Human accept/reject persists once; participant/anonymous and duplicate-review operations are denied.

**Coach talking points**

- Exact reference order is variance, patterns, features, improvement; no dynamic routing.
- No native model tool exists: the approved action is a human-only secured review, not retraining.
- Portal manual handoffs are development aids, not proof of automated execution.

**Common blockers and recovery**

- `Pipeline.RunAsync` passes all prior receipts; `Review` requires four stages and Awaiting review status.
- Hidden buttons are insufficient: prove server denial, not client-side role selection.
- Observed weather can diagnose errors but future features need forecasts available at issuance.

**Hint escalation**

- Ask who owns authority; inspect the callable operation; then reveal completion/duplicate guards.

**Fallback checkpoint**

- Preserve the first two agents; validate remaining contracts and review denial with explicit local test identities.
- Local test success does not earn live coordination credit.

**Demo and debrief prompts**

- Show which earlier finding changes the final recommendation and who can approve the disposition.

**Security and governance reminders**

- No coach credentials in learner output; sample accounts are not Azure identities.
- A review never selects production features, retrains or deploys a model.

## Challenge 4 — Harden & Demo

**Objective and expected outcome**

- Demonstrate all 16 evaluation cases and a failure-stopping prefix followed by a repaired new investigation.

**Completion evidence**

- Broken second stage leaves one accepted receipt, failed state and no later agent calls.
- Recovery has a new investigation ID and four actual response IDs; the failed audit remains unchanged.

**Coach talking points**

- Reference tests cover deterministic arithmetic, invalid reports, lockout, isolation and orchestration.
- Test adapters are explicitly local-only; runtime acceptance needs actual service invocation.
- One concurrent investigation, four calls and 180 seconds are the reference execution budget.

**Common blockers and recovery**

- Inspect the first rejected stage and actual attempted calls separately.
- Never fault a shared coach app for a team test; keep fault injection isolated and restore the exact dependency.

**Hint escalation**

- Inspect first failure, count accepted versus attempted stages, then require a fresh investigation for recovery.

**Fallback checkpoint**

- Demonstrate the last working solution, label remaining cases failed/blocked and retain their inputs.

**Demo and debrief prompts**

- Show the strongest evidence of safe failure and name one unproven claim.

**Security and governance reminders**

- Remove credentials and operational identifiers before sharing; preserve private audits.

## Event wrap-up

### Three-minute demonstration sequence

1. Show anchor metrics and progressively supported hypotheses.
1. Inspect real response lineage, sparse-history caveats and a failed upstream case.
1. Demonstrate a human disposition and a denied unauthorized action.

### Cross-challenge regression checks

- [ ] Foundation request still succeeds with scoped identity.
- [ ] MVP arithmetic remains exact at both thresholds.
- [ ] Grounding excludes target/future rows and invented citations.
- [ ] Human action retains server-side authorization.
- [ ] Hardened run fails safely and recovers under a new ID.

### Debrief prompts

- What did separate specialists add beyond a simpler single agent?
- Which hypotheses need time-ordered out-of-sample experiments before production use?
- What changes would durable multi-instance operation and production identity require?

### Handoff and cleanup

- Deliver redacted findings and test summaries; keep access notes and operational receipts private.
- Obtain explicit teardown authority for each exact target; never delete a shared or reference group.
- Packages are locally validated, not a deployed event or a measured forecasting improvement.
- The three-hour plan has not been validated by a timed learner pilot.
