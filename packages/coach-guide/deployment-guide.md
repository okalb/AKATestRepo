# Private deployment guide

These are instructions for a separately authorized event rollout, not permission to execute it.
No new coach or team environment has been deployed during composition.

## Exact isolation targets

| Target | azd environment | Resource group |
| --- | --- | --- |
| Coach | `universal-03-forecast-accuracy-coach` | `rg-universal-03-forecast-accuracy-coach` |
| Team 01 | `01-universal-03-forecast-accuracy-hack` | `rg-01-universal-03-forecast-accuracy-hack` |

Default team count is one; use the event manifest as the source of truth.
Never select the reference's environment, receipt directory, project or app for a new event.
Each target can use a different subscription; confirm its tenant, subscription, region and account separately.

## Before provisioning

1. Obtain explicit event rollout authority for the exact coach and team targets.
1. Verify existing CLI/azd identity metadata agree; never sign in or change shared defaults automatically.
1. Validate the destination's complete service/SKU/model/version/type, capacity, policy and scoped RBAC.
1. Review what-if, estimated total cost, processing geography and model lifecycle with the user.
1. Confirm required human control/data administration and separate least-privilege workload access.

Linux B1 eligibility is Microsoft.Web quota, not Compute B-family quota.
Metadata and what-if do not reserve allocation capacity.
No destination may inherit historical quota or approval from the reference.

## Coach installation

From the sanitized `coach` project, select/create the exact coach azd environment.
Set these azd values to reviewed destination values, without embedding them in public files:

| Variable | Required value |
| --- | --- |
| `AZURE_SUBSCRIPTION_ID` | Confirmed destination subscription |
| `AZURE_RESOURCE_GROUP` | Exact coach group above |
| `AZURE_LOCATION` | Validated destination common region |
| `AZURE_MODEL_NAME` | Reviewed available model |
| `AZURE_MODEL_VERSION` | Exact reviewed version |
| `AZURE_MODEL_DEPLOYMENT_TYPE` | Reviewed deployment type |

Run `python scripts\install.py prepare` before azd evaluates parameters.
This resolves the human principal and inherited administrative roles, with no directory write.
Missing model/location values fail explicitly; there is no reference-evidence fallback.
Default capacity is 30 units; review actual destination requirements and parameterize any reviewed change.

For the authorized target, `azd up` runs the hooks and publishes the application.
Postprovision creates/reuses owned agent versions, generates unique account access, then configures the app.
Failed ownership checks or changed target bindings must be investigated, not bypassed by deleting receipts.
Repeat the same environment after an in-scope repair; do not silently create another destination.

## Participant isolation

Select/create Team 01's exact azd environment from the `participant` project.
Explicitly set its subscription, `AZURE_LOCATION` and exact resource group before what-if and authorized `azd up`.
The template only tags the resource group: it has no services, load hook, application endpoint or prebuilt agents.
Confirm the empty boundary before learner-created resources exist.
Preprovide only reviewed team-scoped create/access and necessary role-assignment authority.
No learner receives the coach administrator identity or credentials.

## Local sample accounts and delivery

The coach app uses local sample accounts, not participants' Microsoft identities.
Login is the destination app URL plus `/Login`; retrieve the actual URL privately from installed access notes.

| Username | Role | Delivery file |
| --- | --- | --- |
| `participant` | Analyst; own investigations only | `.private/<environment>/participant-access.json` |
| `coach` | Data scientist; completed-case disposition | `.private/<environment>/coach-access.json` |

Generate destination-specific passwords through the installer; never copy source credentials.
It restricts private-directory ACLs before writing generated access/bootstrap settings.
Deliver participant and coach files separately; never put the directory in archives, source or shared screens.
The minimum participant starter has no app account or login URL.

Azure runtime calls use managed identity and scoped Foundry RBAC.
Sample passwords are not Azure credentials; no Entra application registration or consent-admin step is required.

## Runtime and administrator acceptance

After rollout, retain exact commands/results privately and verify:

- Real baseline inference and all four ordered managed-identity app responses.
- Correct +8,000, +17.8% forecast-relative variance and separate 15.1% actual-relative APE.
- 729 earlier historical days, grounded source IDs, counts, caveats and forecast-time feature constraints.
- First-day sparse history, invalid/missing upstream stopping and repaired new-run success.
- Login/logout, anonymous and wrong-role denial, account ownership, lockout, secure cookies and CSRF.
- Coach accept/reject and duplicate-review denial, with no model changes.
- Full human resource administration plus safe Foundry agent/response and SCM data CRUD using the human's tokens.

Use disposable data for administrator probes and record successful cleanup.
The app's managed identity and local coach login are not substitutes for human Azure-admin access proof.
Keep one worker, one process, one slot; do not scale or use slot swaps with the file-backed state.

## Recovery and cleanup

Preserve durable audits; correct the first failing dependency and create a new investigation.
Do not replay generated outputs as real inference or replace a missing service with a mock.
Consult private Finale for challenge-specific recovery and analytical caveats.

Teardown requires an explicit request naming the exact environment and group.
Enumerate the two exact targets above before any `azd down` or group deletion.
Deleting a group destroys its persistent audit; stopping the app can leave hosting-plan charges.
Never use wildcard or subscription-wide cleanup.
