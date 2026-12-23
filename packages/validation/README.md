# Local package validation

Composition trace: `9acd61f5686a40c4924b954cfaaef52a`.
Approved reference remains unchanged.
This receipt describes new package-local checks, not a new deployed coach or event.

## Reproduce

From the FBC Builder repository root:

```powershell
python generated-scenarios\universal-03-forecast-accuracy\packages\validation\validate_packages.py all
```

The script records each exact command and exit code in [local-checks.json](local-checks.json).
It stops at the first failure and sets `allCommandsPassed` only when every required command succeeds.
Read individual logs alongside that structured evidence.

## Observed results

| Check | Result |
| --- | --- |
| Coach Bicep build/lint | Passed; no diagnostics |
| Participant Bicep build/lint | Passed; no diagnostics |
| Coach Release build | Passed; zero warnings/errors |
| Coach application tests | 21 passed; zero failed/skipped |
| Coach installer guards | Six passed; all cloud writes mocked |
| Starter status | Exact not-configured shape and null URL |
| Starter source/compiled denylist | Only resource-group tags; no service or hook |
| Package boundaries | Source fidelity, provenance, schemas, target isolation, parity and safety passed |
| Skillable | Passed for media-communications |
| Release archives | Passed exact membership, SHA-256 comparison and CRC checks |
| Reference approval | Passed after package creation |

## Corrections during validation

Initial content validation identified eight overlength Markdown lines.
They were shortened and challenge copies resynchronized before the successful complete validation.
The first boundary check exposed physical junction resolution outside the repository.
The checker now resolves repository context from the invocation directory while preserving the logical scenario path.
No reference file, credential, approval or deployed environment was altered to fix either issue.

## Release boundary

[Learner archive](../release/learner.zip) contains only `hack/` and `participant/`.
[Private coach archive](../release/coach-private.zip) contains only `coach/` and `coach-guide/`.
The [release manifest](release-manifest.json) records archive and member hashes.
Archives exclude caches, build output, compiled ARM, operational receipts, private files and environment state.
The private coach archive is not suitable for a public repository or learner download.

The package fingerprint receipt additionally binds the package source, local evidence and archives to the approval.
Any package edit invalidates that receipt and requires applicable revalidation and re-recording.

## Limitations

- No new Azure readiness, provisioning, live application test or event deployment occurred.
- A new destination must independently pass region/model/version/SKU/quota/policy/RBAC and runtime acceptance.
- App tests use explicit test-only adapters; they are not cloud inference evidence.
- The authored three-hour schedule has not had a timed mixed-skill learner pilot.
- Portal tests alone do not prove external orchestration or server-side review authorization.
- Challenge 3 uses the approved human-review action, not an invented model-selected tool.
- The solution is synthetic, single-instance and nonproduction, with no measured forecasting improvement.

Packages validated; event not deployed. Publication remains a separate user choice.
