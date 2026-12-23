# Adatum Corporation forecast investigation solution

Private coach solution, sanitized from the approved reference.
This copy has not been deployed. Do not copy reference environment state or credentials into it.

## Local checks

```powershell
dotnet build Forecast.sln -c Release
dotnet test Forecast.sln -c Release --no-build
python -m unittest discover -s tests -p test_install.py
az bicep build --file infra\main.bicep
az bicep lint --file infra\main.bicep
```

Tests use test-only adapters; they do not prove live Foundry invocation.
The production application has no mock-success mode.

## Separately authorized installation

Use the private deployment guide distributed with this solution.
The required environment is `universal-03-forecast-accuracy-coach`;
the group is `rg-universal-03-forecast-accuracy-coach`.
Configure explicit destination subscription, region and model name/version/deployment type before preparation.
Run destination-specific quota, policy, role and what-if checks before provisioning.
No reference region or model is selected automatically.

The azd hooks run `scripts/install.py prepare` before provisioning and `install` afterwards.
The latter installs owned version-pinned agents, generates unique local-app passwords and configures the app.
It binds private receipts to the destination and rejects reuse for another target.
The administrator uses their Azure identity; the workload uses its project-scoped managed identity.
No Microsoft Entra sample-app registration or administrator consent is required.

## Local sample accounts

Sign in at the destination app URL followed by `/Login`.
`participant` investigates and sees their own cases; `coach` reviews completed recommendations.
Retrieve generated credentials separately from `.private/<environment>/participant-access.json`
and `.private/<environment>/coach-access.json`.
Only deliver participant access to learners and coach access to authorized data-scientist coaches.
These private files, password hashes, app settings and `.azure` state are excluded from source and archives.

Keep one process, one worker and one slot.
The persistent home directory contains account hashes, lockout state, session keys and investigation audits.
Do not export it as a learner fixture.
No review retrains or changes a model.
