using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Forecast.Web.Models;

/// <summary>A synthetic daily forecast snapshot and its later observed outcome.</summary>
public sealed record AttendanceDay(
    int Id, DateOnly Date, DateTimeOffset ForecastIssuedAt, int Forecast, int? Actual,
    string EventType, int ExpectedEventAttendance, int EventStartHour,
    string ForecastWeather, string? ActualWeather, bool Holiday, int PlannedHours);

/// <summary>Deterministic metrics with explicitly different percentage denominators.</summary>
public sealed record Variance(int Difference, decimal ForecastRelativePercent, decimal? ActualRelativeApe, bool Significant);

/// <summary>A descriptive historical comparison; not a causal or significance test.</summary>
public sealed record Comparison(
    string EvidenceId, string Factor, int SampleCount, int ControlCount,
    decimal? MeanVariancePercent, decimal? ControlMeanVariancePercent,
    decimal? DifferenceStandardError, string Assessment, ImmutableArray<int> ExampleDayIds);

/// <summary>The bounded ground truth passed to each analytical stage.</summary>
public sealed record EvidencePacket(
    AttendanceDay Day, Variance Metrics, int HistoricalDays,
    ImmutableArray<Comparison> Comparisons, ImmutableArray<string> AllowedEvidenceIds);

/// <summary>A proposed future experiment, never an approved model change.</summary>
public sealed record FeatureHypothesis(string Feature, string Rationale, string ValidationPlan);

/// <summary>Portable analytical findings; never private model reasoning.</summary>
public sealed record AgentReport(
    int Stage, string Summary, ImmutableArray<string> EvidenceIds,
    ImmutableArray<FeatureHypothesis> Hypotheses, ImmutableArray<string> Caveats);

/// <summary>An auditable, version-pinned handoff in the sequential investigation.</summary>
public sealed record StageReceipt(
    int Stage, string AgentName, string AgentVersion, string ResponseId,
    string InputHash, string PreviousHash, string HandoffHash, DateTimeOffset CompletedAtUtc, AgentReport Report);

/// <summary>Explicit human disposition of a recommendation, not permission to change a model.</summary>
public sealed record Review(string Reviewer, string Decision, string Notes, DateTimeOffset ReviewedAtUtc);

/// <summary>A durable investigation with progressively accumulated stage receipts.</summary>
public sealed record Investigation(
    int Id, string Owner, string Question, EvidencePacket Evidence, string Status,
    ImmutableArray<StageReceipt> Stages, string? Error, Review? Review, DateTimeOffset CreatedAtUtc);

/// <summary>A server-assigned local role and salted password hash with persistent lockout.</summary>
public sealed record Account(
    int Id, string Username, string Role, string PasswordHash, int FailedAttempts, DateTimeOffset? LockedUntil);

/// <summary>Single-instance durable application state.</summary>
public sealed record Database(ImmutableArray<Account> Accounts, ImmutableArray<Investigation> Investigations);

/// <summary>Shared strict JSON contracts for grounding, persistence and handoffs.</summary>
public static class ContractJson
{
    /// <summary>Rejects unmapped fields in model reports and preserves camel-case portable contracts.</summary>
    public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
        RespectRequiredConstructorParameters = true
    };
}
