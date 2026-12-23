# Private solution overview

Industry: Media & Communications. Business units: `["generic"]`, with no department targeting.
Adatum Corporation's wholly synthetic attendance workflow serves analysts and data-scientist reviewers.
The operator separately administers Azure; there are no selected cross-unit handoffs.

## Setup architecture

The sanitized `coach` project preserves the approved complete application.
One AIServices S0 account contains a direct child project and configurable model deployment.
A Linux B1 App Service runs the .NET 10 application on one worker.
Public authenticated HTTPS is the reviewed nonproduction design, not an exception to a private requirement.

AVM modules provide account, plan and site; direct ARM resources provide the project and extension roles.
The human deployer gets full scenario control/data administration; the workload gets project-scoped Foundry User.
Project identity separately gets account-scoped Foundry User.
No app registration, Graph consent, Search, Cosmos, VNet, Bastion or VM is part of this solution.

azd preprovision verifies target and human identity; postprovision installs owned agent versions and account settings.
Web publication includes the approved 730-row seed, read by `SampleDataService`.
Persistent account hashes, lockout, session keys and audit files live outside web content under persistent home.

## Agent and data path

`Analytics.Calculate` uses decimal arithmetic and tests unrounded inclusive thresholds.
`Analytics.Build` excludes target/future observations, calculates four comparison groups and records counts.
Fewer than five samples or controls is explicitly insufficient evidence.
No statistical significance or causal effect is established.

The application calls four prompt agents in a fixed order:

1. Forecast Variance Analyst.
1. Pattern Investigation Analyst.
1. Feature Discovery Specialist.
1. Forecast Improvement Advisor.

`FoundryClient` uses ManagedIdentityCredential in production and documented project Responses REST calls.
Every agent receives deterministic evidence and the full validated preceding reports.
`Pipeline.ValidateReport` rejects wrong stages, invented citations, absent caveats and missing hypotheses.
Input and preceding-handoff hashes link durable receipts containing actual response IDs and pinned versions.

There are at most four calls, one concurrent investigation and a 180-second deadline.
Failure persists the accepted prefix and a failed status; a new case is the retry boundary.
Successful completion becomes Awaiting review; only a server-authorized coach can accept/reject once.
The review is an auditable disposition, never a forecasting-model change.

## Learner architecture

The starter creates no workload resources: it tags an isolated group and distributes local fixtures/contracts.
All Foundry resources and analytical agents are learner-built.
The full hosting/persistence implementation above is coach-only, not a prescribed learner topology.
The private package contract contains the complete omission/resource matrix.

Portal tests establish individual agent behavior, not automated collaboration.
The SDK route and external application boundary can establish real ordered execution and authorization.
The challenge 3 action adapts the template's tool milestone to the approved human-review operation.
It does not add native function calling or make the model approve itself.

## Known limitations

The original reference had independently observed runtime acceptance; this new copy has local validation only.
No new URL, readiness or service result is inherited.
The reference model was Legacy and marked for inference retirement on 2027-04-14.
Destination model/version/type and region are explicit inputs requiring fresh eligibility review.
Global deployments can process outside a resource region; do not imply residency guarantees.

The system is synthetic, single-instance and nonproduction.
Narrative findings can be wrong despite valid citations; human numerical/evidence review remains necessary.
There is no measured real-world forecast improvement, automatic model update or production availability claim.
The three-hour budget is an authored plan, not an observed timed learner pilot.

## Local verification and later rollout

Local checks cover both IaC roots, copied app and installer, intended incomplete starter, safety/parity and archives.
After a separate rollout request, verify model inference, four real responses, grounding, review denial,
sparse history, failure/recovery and complete administrator resource/data CRUD.
A homepage, provisioned group or local test adapter never replaces these checks.
