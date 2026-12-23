using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Azure.Identity;
using Forecast.Web.Models;

namespace Forecast.Web.Services;

/// <summary>Enforces a fixed, failure-stopping investigation with durable evidence lineage and human review.</summary>
public sealed class Pipeline(StateStore store, IAgentClient agents, ILogger<Pipeline> logger)
{
    private readonly SemaphoreSlim capacity = new(1, 1);

    /// <summary>Runs all four specialists progressively; failures are persisted and never represented as recommendations.</summary>
    public async Task<Investigation> RunAsync(
        string owner, string question, EvidencePacket evidence, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question) || question.Length > 1000)
            throw new InvalidDataException("Enter an investigation question between 1 and 1,000 characters.");
        if (!await capacity.WaitAsync(0, cancellationToken))
            throw new InvalidDataException("An investigation is already running. Retry after it completes.");
        Investigation? investigation = null;
        try
        {
            investigation = store.Transact(database =>
            {
                var id = database.Investigations.IsEmpty ? 1 : database.Investigations.Max(item => item.Id) + 1;
                var item = new Investigation(id, owner, question, evidence, "Running", [], null, null, DateTimeOffset.UtcNow);
                return (database with { Investigations = database.Investigations.Add(item) }, item);
            });
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(180));
            for (var stage = 1; stage <= 4; stage++)
            {
                var input = JsonSerializer.Serialize(new
                {
                    investigationId = investigation.Id,
                    stage,
                    question,
                    evidence,
                    previousFindings = investigation.Stages,
                    instruction = "Use only cited synthetic evidence. Return the specified JSON report, not markdown."
                }, ContractJson.Options);
                var response = await agents.InvokeAsync(stage, input, timeout.Token);
                ValidateReport(stage, response.Report, evidence);
                var previousHash = investigation.Stages.LastOrDefault()?.HandoffHash ?? "start";
                var inputHash = Hash(input);
                var handoffHash = Hash(JsonSerializer.Serialize(new
                {
                    stage, response.AgentName, response.AgentVersion, response.ResponseId,
                    inputHash, previousHash, response.Report
                }, ContractJson.Options));
                var receipt = new StageReceipt(stage, response.AgentName, response.AgentVersion, response.ResponseId,
                    inputHash, previousHash, handoffHash, DateTimeOffset.UtcNow, response.Report);
                investigation = investigation with { Stages = investigation.Stages.Add(receipt) };
                Save(investigation);
            }
            investigation = investigation with { Status = "Awaiting review" };
            Save(investigation);
            return investigation;
        }
        catch (Exception error) when (error is HttpRequestException or JsonException or InvalidDataException
            or OperationCanceledException or AuthenticationFailedException or KeyNotFoundException)
        {
            logger.LogError(error, "Investigation {InvestigationId} stopped without a completed recommendation",
                investigation?.Id);
            if (investigation is null) throw;
            investigation = investigation with
            {
                Status = "Failed",
                Error = error is OperationCanceledException
                    ? "Investigation cancelled or exceeded its time budget."
                    : $"Investigation stopped: {error.GetType().Name}. Inspect server logs for the failed operation."
            };
            Save(investigation);
            return investigation;
        }
        finally { capacity.Release(); }
    }

    /// <summary>Rejects malformed stages, fabricated citations, missing caveats and non-actionable hypotheses.</summary>
    public static void ValidateReport(int stage, AgentReport report, EvidencePacket evidence)
    {
        if (report.Stage != stage || string.IsNullOrWhiteSpace(report.Summary) || report.Summary.Length > 6000 ||
            report.EvidenceIds.IsDefaultOrEmpty || report.EvidenceIds.Any(id => !evidence.AllowedEvidenceIds.Contains(id)) ||
            report.Caveats.IsDefaultOrEmpty || report.Caveats.Any(string.IsNullOrWhiteSpace) ||
            report.Hypotheses.IsDefault || (stage >= 3 && report.Hypotheses.IsEmpty) ||
            report.Hypotheses.Any(item => item is null || string.IsNullOrWhiteSpace(item.Feature) ||
                string.IsNullOrWhiteSpace(item.Rationale) || string.IsNullOrWhiteSpace(item.ValidationPlan)))
            throw new InvalidDataException($"Stage {stage} returned an invalid evidence handoff.");
    }

    /// <summary>Records a coach-only recommendation disposition exactly once; does not modify any model.</summary>
    public Investigation Review(int id, string actor, bool isCoach, string decision, string notes)
    {
        if (!isCoach) throw new UnauthorizedAccessException("Only a data-scientist coach may review.");
        if (decision is not ("Accepted" or "Rejected") || string.IsNullOrWhiteSpace(notes) || notes.Length > 2000)
            throw new InvalidDataException("Choose Accepted or Rejected and provide review notes (maximum 2,000 characters).");
        return store.Transact(database =>
        {
            var current = database.Investigations.Single(item => item.Id == id);
            if (current.Status != "Awaiting review" || current.Stages.Length != 4 || current.Review is not null)
                throw new InvalidDataException("Only an unreviewed, completed investigation may be reviewed.");
            var reviewed = current with
            {
                Status = "Reviewed",
                Review = new(actor, decision, notes, DateTimeOffset.UtcNow)
            };
            return (database with { Investigations = database.Investigations.Replace(current, reviewed) }, reviewed);
        });
    }

    private void Save(Investigation investigation) => store.Transact(database => (database with
    {
        Investigations = database.Investigations
            .Select(item => item.Id == investigation.Id ? investigation : item).ToImmutableArray()
    }, true));

    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
