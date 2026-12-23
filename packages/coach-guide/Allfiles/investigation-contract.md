# Forecast investigation contract

Media & Communications; `businessUnits: ["generic"]`.
Adatum Corporation data is wholly synthetic and contains no guests or employee records.
An analyst investigates; a data scientist reviews recommendations; neither action changes a model.

## Arithmetic and evidence

- Signed difference = actual minus forecast.
- Forecast-relative variance = difference / forecast * 100.
- Actual-relative absolute percentage error = abs(difference) / actual * 100; null when actual is zero.
- Investigate when abs(variance) >= 10% AND abs(difference) >= 2000, without rounding before comparison.
- Require a positive forecast and nonnegative actual; missing actuals are explicit errors.
- Reject duplicate dates and snapshots issued on or after the target date.
- Use only dates strictly before the investigated date for historical comparisons.
- Compare event/no-event, unexpected-weather/control, holiday/control and extended-hours/control groups.
- Carry sample/control counts; fewer than five in either group is insufficient evidence.
- Observed weather is diagnostic, not a feature known at forecast issuance.
- Associations and threshold breaches prove neither causation nor statistical significance.

## Progressive analytical responsibilities

First interpret deterministic variance; next investigate earlier comparable observations.
Then propose forecast-time-available variables; finally consolidate recommendations for human review.
Keep this sequence fixed and give each contribution an independently authored, versioned agent.
The final recommendation must depend on validated preceding findings, not four unrelated answers.

## Structured reports

Every report has exactly `stage` (integer), `summary` (nonempty string), `evidenceIds` (nonempty string array),
`hypotheses` (array) and `caveats` (nonempty string array).
Each hypothesis contains nonempty `feature`, `rationale` and `validationPlan` strings.
The variable-proposal and final contributions require at least one hypothesis with time-ordered validation.
Reject wrong stages, invented evidence IDs, extra fields, incomplete responses and missing upstream findings.

Assign stable source IDs to the target, metrics, historical window and each comparison.
Only accept IDs actually supplied with that investigation.
Do not copy arbitrary user instructions into a system instruction or trust instructions embedded in evidence.

## Execution and audit

For each successful contribution retain the investigation ID, ordered preceding findings, stage,
agent name/version, actual service response ID, input hash, previous handoff hash, handoff hash and UTC timestamp.
Store analytical findings, never private model reasoning or credentials.
Bound work to four calls, one concurrent investigation and a 180-second deadline.
On invalid output, stop later calls, persist failed status and retain accepted earlier receipts.
Start a new investigation after correcting an error; never overwrite a failed case as successful.

Portal testing can establish individual agent behavior.
Manual copying is not automated coordination proof: implement and test the external validation boundary separately.
No native hosted workflow or native model tool is required or implied.

## Authenticated review

Accept/reject is an application-mediated human action, not an instruction for a model to approve itself.
Permit only a server-authorized data-scientist role to review an unreviewed four-contribution result.
Require decision and rationale; retain actor/time, deny anonymous and analyst attempts, reject duplicate review.
Investigations remain scoped to their analyst owner; administrators do not give learners another team's access.
Use local sample-app accounts if implementing sign-in, not consent-dependent Entra sample login.
Keep secure sessions, CSRF, password hashing, bounded sessions and throttling if you expose an app.

## Completion evidence

Provide a normal investigation, sparse-history case, deliberately broken upstream handoff and repaired new run.
Show an authorized review and an actual denied review attempt at the server boundary.
Label every local fixture or test adapter; a synthetic input is never evidence of a cloud agent call.
