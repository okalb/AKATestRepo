# Forecast accuracy investigation

Private coach source: retain this entire root in a private repository.
Use [solution overview](solution-overview.md), [deployment guide](deployment-guide.md)
and [Finale](Instructions/media-communications/99-finale.md) for private facilitation.
The five challenge pages and learner payloads are exact public-source copies.

Build Microsoft Foundry agents that investigate synthetic attendance errors and support human analytical review.
Total: **180 minutes = 10 kickoff + 150 build + 20 wrap-up**.

## Scenario

Adatum Corporation investigates synthetic entertainment attendance forecast errors.
Build progressive analytical findings for a data scientist to review; never change a forecasting model.
Scope is Media & Communications, `["generic"]`, with no department targeting.

Your analyst asks why actual attendance exceeded forecast and what to investigate next.
Your outcome is supported hypotheses, not a promise of better forecasts.

**Business scope:** A typical entertainment workflow, with analyst ownership and data-scientist review.
Generic does not mean every business unit.

## Schedule

| Page | Time | Running build total | Outcome |
| --- | --- | --- | --- |
| [Secure Foundation][c0] | 25 min | 25 min | Isolated identity and real inference |
| [Build the MVP][c1] | 30 min | 55 min | Useful variance-agent response |
| [Ground It][c2] | 35 min | 90 min | Earlier-only historical evidence |
| [Give It Tools][c3] | 35 min | 125 min | Consolidated findings and human action |
| [Harden & Demo][c4] | 25 min | 150 min | Evaluation and recoverable failure |
| **Build total** | **150 min** | **150 min** | One progressive solution |

The action in challenge 3 is an authenticated application-mediated human review.
This lab does not claim model-selected tools, native workflow orchestration or autonomous model changes.

## Prerequisites

| Requirement | Validation |
| --- | --- |
| Assigned team environment | Read the exact team resource group |
| Reviewed service/model budget | Operator confirms destination eligibility |
| Scoped build permissions | Create only inside the reviewed team boundary |
| Portal route | Existing Azure sign-in and Foundry access |
| SDK route | Runtime SDK prerequisites and existing developer identity |
| Local fixtures | Open [lab files](Allfiles/README.md) |

Ask the operator about real permission failures.
Never use another team's scope or request directory-wide authority to continue.

## Starter boundary

The starter provides an isolated resource group plus local synthetic files.
It contains no application, model, project, agent or completed analytical implementation.

Minimum starting architecture: your team -> its authorized resource group and local downloads.
You determine the remaining components and implement them.

The starter's `not-configured` result is intentional.
It is not a successful agent response or proof of a cloud deployment.

## Kickoff: 10 minutes

1. Read the scenario and agree on the analyst's question.
1. Inspect the starter boundary and synthetic-data notice.
1. Divide implementation work without breaking the progressive dependencies.
1. Agree where to retain private execution evidence and redacted demonstration results.

## Working agreement

- Build every analytical agent yourself.
- Keep the requested progressive investigation fixed rather than dynamically selecting specialists.
- Carry validated earlier findings forward.
- Keep authoritative calculations and authorization outside model judgment.
- Keep one continuously working checkpoint.
- Do not redesign the solution during hardening.

## Numerical acceptance

The anchor day has forecast 45,000 and actual 53,000.
Distinguish +8,000 and +17.8% forecast-relative variance from 15.1% actual-relative absolute percentage error.

Investigate when absolute forecast-relative variance is at least 10%
and absolute attendance difference is at least 2,000.
Compare unrounded values, even when displayed percentages round to a boundary.

The [investigation contract](Allfiles/investigation-contract.md) defines all report and failure requirements.
The [evaluation cases](Allfiles/evaluation.json) make the acceptance checks observable.

## Evidence discipline

Retain actual service response IDs and agent versions in private team evidence.
Keep local unit-test results separate from live inference results.

Use source IDs and counts to support findings.
A citation alone does not establish that every sentence is accurate.

Reject future-data leakage and causal claims unsupported by experiments.
Propose time-ordered out-of-sample validation rather than claiming measured improvement.

## Low-code and code-first routes

Every challenge lists the Foundry portal route first.
The collapsed SDK route targets the same observable outcome.

Portal testing proves individual agent behavior.
You still implement the external validation, audit and review boundary; manual copying is not automation proof.

Use the [verified runtime documentation][runtime] for SDK prerequisites and versioned agent behavior.
No native portal workflow is assumed.

## Recovery

Preserve the latest working checkpoint before adding a capability.
Do not overwrite a failed investigation when repairing a dependency.

Each challenge supplies a fallback that keeps useful local work moving.
Fallback inputs are explicitly synthetic and earn no live-response credit.

If authentication or quota blocks inference, retain the exact blocker.
Continue independent local work without inventing success or broadening access.

## Sample application access

No sample application or credentials exist in the minimum starter.
If you build an application, document its login URL and server-assigned roles.

Use local sample accounts with unique deployment passwords and secure credential delivery.
Retrieve only participant access from the event operator; never place passwords in these instructions.

Azure resource access uses managed identity or DefaultAzureCredential.
Local application passwords do not authenticate Azure calls.

## Security

- Use only the provided synthetic records.
- Never publish tokens, passwords, resolved endpoints, tenant details or subscription identifiers.
- Preserve ownership checks and human-only review.
- Deny anonymous and wrong-role review attempts at the callable server boundary.
- Use managed identity for deployed workload access.
- Do not add a training or production-model mutation capability.

## Wrap-up: 20 minutes

Use three minutes per demonstration, with remaining time for shared review.
Show the working result, its limits and the evidence that supports your claims.

1. Run the anchor investigation and inspect progressive findings.
1. Show source lineage and one failed upstream case.
1. Demonstrate authorized human review and a denied analyst attempt.

## Demonstration evidence checklist

- [ ] Correct, separately labelled percentages and inclusive threshold.
- [ ] Historical findings with sample/control counts.
- [ ] Forecast-time-available feature hypotheses.
- [ ] Actual dependent responses and a failure-stopping boundary.
- [ ] Authenticated human review with no model mutation.
- [ ] Evaluation results, including blocked or failed cases.

## Handoff and cleanup

Share only redacted analytical findings and test summaries.
Keep credentials and operational identifiers private.

Ask the operator before removing resources.
Stopping an application may leave its hosting plan billable.

## Resources

Use [resources.md](resources.md) for verified documentation and local files.
These materials are locally authored packages, not evidence that a new event has been deployed.

[c0]: Instructions/media-communications/00-secure-foundation.md
[c1]: Instructions/media-communications/01-build-the-agent.md
[c2]: Instructions/media-communications/02-ground-it.md
[c3]: Instructions/media-communications/03-give-it-tools.md
[c4]: Instructions/media-communications/04-harden-and-demo.md
[runtime]: https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/runtime-components
