# Adatum Corporation forecast investigation starter

Industry: Media & Communications. Scope: `["generic"]`, without department targeting.
Start with isolation and synthetic files, not a finished application or an agent.

## What exists

The infrastructure tags an isolated team resource group.
There is no Foundry resource, model, agent, app, database, network or deployed application URL.
The local `data` directory contains the 730-day synthetic attendance fixture, contracts and evaluation cases.
Learners choose and build the omitted capabilities.

```powershell
python scripts\starter_status.py
az bicep build --file infra\main.bicep
az bicep lint --file infra\main.bicep
```

The status must be `not-configured` with a null application URL.
It is a local diagnostic, not a successful cloud call.

## Event operator setup

Only a separate event-deployment request authorizes provisioning.
Team 01 uses environment `01-universal-03-forecast-accuracy-hack`
and group `rg-01-universal-03-forecast-accuracy-hack`, never a solution environment.
Set the destination subscription and `AZURE_LOCATION` explicitly in azd; no region is embedded in the template.
The operator reviews destination model/service eligibility, what-if, budget and team-scoped permissions.
Bootstrap access must permit the team's reviewed resource creation and necessary scoped role assignments;
if denied, stop that operation and ask the event operator rather than seeking broader directory rights.

## Sample application access

No sample application or credentials are preprovided by this starter.
If you build one, use local server-assigned roles, unique passwords and separate private delivery.
Document the login URL and `participant` role without publishing a password.
For a deployed sample, retrieve only your participant access note from the event operator.
Azure service calls still use managed identity or DefaultAzureCredential, never sample-app passwords.

Preserve analyst ownership and data-scientist review; no action changes the forecasting model.
