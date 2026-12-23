using System.Collections.Immutable;
using System.Text.Json;
using Forecast.Web.Models;
using Forecast.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace Forecast.Tests;

/// <summary>Exercises the scenario-specific numerical, coordination, persistence and human-gate boundaries.</summary>
public sealed class InvestigationTests : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "forecast-test-" + Guid.NewGuid().ToString("N"));

    /// <summary>Checks exact denominator semantics rather than a plausibly rounded narrative.</summary>
    [Fact]
    public void BaselineUsesCorrectDenominators()
    {
        var metrics = Analytics.Calculate(45000, 53000);
        Assert.Equal(8000, metrics.Difference);
        Assert.Equal(17.8m, Math.Round(metrics.ForecastRelativePercent, 1));
        Assert.Equal(15.1m, Math.Round(metrics.ActualRelativeApe!.Value, 1));
        Assert.True(metrics.Significant);
    }

    /// <summary>Both thresholds are inclusive and neither may be replaced by a rounded comparison.</summary>
    [Theory]
    [InlineData(20000, 22000, true)]
    [InlineData(20000, 18000, true)]
    [InlineData(20000, 21999, false)]
    [InlineData(45000, 47000, false)]
    [InlineData(10000, 11500, false)]
    public void ThresholdRequiresBothConditions(int forecast, int actual, bool expected) =>
        Assert.Equal(expected, Analytics.Calculate(forecast, actual).Significant);

    /// <summary>Undefined or invalid inputs cannot masquerade as zero error.</summary>
    [Fact]
    public void InvalidInputsFailAndZeroActualHasUndefinedApe()
    {
        Assert.Throws<InvalidDataException>(() => Analytics.Calculate(0, 100));
        Assert.Throws<InvalidDataException>(() => Analytics.Calculate(100, null));
        Assert.Throws<InvalidDataException>(() => Analytics.Calculate(100, -1));
        Assert.Null(Analytics.Calculate(100, 0).ActualRelativeApe);
    }

    /// <summary>Verifies the requested output shape, historical-only evidence and planted/control relationships.</summary>
    [Fact]
    public void FixtureHas730DaysAndHistoryExcludesTargetAndFuture()
    {
        var days = Fixture();
        Assert.Equal(730, days.Length);
        Assert.Equal(new DateOnly(2024, 11, 19), days[0].Date);
        Assert.Equal(new DateOnly(2026, 11, 18), days[^1].Date);
        Assert.Equal(730, days.Select(day => day.Date).Distinct().Count());
        Assert.All(days, day => Assert.True(day.ForecastIssuedAt.Date < day.Date.ToDateTime(TimeOnly.MinValue)));
        var evidence = Analytics.Build(days, days[^1].Date);
        Assert.Equal(729, evidence.HistoricalDays);
        var events = evidence.Comparisons.Single(item => item.EvidenceId == "events");
        Assert.True(events.SampleCount >= 20);
        Assert.True(events.ControlCount >= 100);
        Assert.True(events.MeanVariancePercent - events.ControlMeanVariancePercent > 10);
        var weather = evidence.Comparisons.Single(item => item.EvidenceId == "weather");
        Assert.True(weather.MeanVariancePercent < weather.ControlMeanVariancePercent);
        var initial = Analytics.Build(days, days[0].Date);
        Assert.All(initial.Comparisons, item => Assert.Equal("Insufficient evidence.", item.Assessment));
        Assert.Throws<InvalidDataException>(() => Analytics.Build([days[0], days[0]], days[0].Date));
        Assert.Throws<InvalidDataException>(() => Analytics.Build(
            [days[0] with { ForecastIssuedAt = DateTimeOffset.UtcNow }], days[0].Date));
    }

    /// <summary>Missing observed weather is excluded from that comparison, not imputed as a control day.</summary>
    [Fact]
    public void MissingWeatherIsExplicitlyExcluded()
    {
        var days = Fixture().Take(15).Select(day => day with { ActualWeather = null }).ToArray();
        var evidence = Analytics.Build(days, days[^1].Date);
        var weather = evidence.Comparisons.Single(item => item.EvidenceId == "weather");
        Assert.Equal(0, weather.ControlCount);
        Assert.Null(weather.MeanVariancePercent);
        Assert.Equal("Insufficient evidence.", weather.Assessment);
    }

    /// <summary>All prior findings and hashes reach the next stage before review can be recorded.</summary>
    [Fact]
    public async Task FourStagesAccumulateEvidenceAndRequireCoachReview()
    {
        using var store = new StateStore(directory);
        var agent = new RecordingAgent();
        var pipeline = new Pipeline(store, agent, NullLogger<Pipeline>.Instance);
        var result = await pipeline.RunAsync("participant", "Investigate the variance.", Evidence(), default);
        Assert.Equal("Awaiting review", result.Status);
        Assert.Equal([1, 2, 3, 4], agent.Stages);
        Assert.Equal(4, result.Stages.Length);
        for (var index = 0; index < 4; index++)
        {
            using var input = JsonDocument.Parse(agent.Inputs[index]);
            Assert.Equal(index, input.RootElement.GetProperty("previousFindings").GetArrayLength());
            Assert.Equal(index == 0 ? "start" : result.Stages[index - 1].HandoffHash,
                result.Stages[index].PreviousHash);
        }
        Assert.Throws<UnauthorizedAccessException>(() =>
            pipeline.Review(result.Id, "participant", false, "Accepted", "Not authorized"));
        var reviewed = pipeline.Review(result.Id, "coach", true, "Accepted", "Evaluate temporal holdout first.");
        Assert.Equal("Reviewed", reviewed.Status);
        Assert.Throws<InvalidDataException>(() =>
            pipeline.Review(result.Id, "coach", true, "Accepted", "Duplicate"));
    }

    /// <summary>A fabricated citation stops downstream execution and persists the partial audit across restart.</summary>
    [Fact]
    public async Task BadSecondHandoffStopsAndPersistsFailure()
    {
        using (var store = new StateStore(directory))
        {
            var agent = new RecordingAgent { BadStage = 2 };
            var pipeline = new Pipeline(store, agent, NullLogger<Pipeline>.Instance);
            var result = await pipeline.RunAsync("participant", "Investigate.", Evidence(), default);
            Assert.Equal("Failed", result.Status);
            Assert.Single(result.Stages);
            Assert.Equal([1, 2], agent.Stages);
            Assert.Throws<InvalidDataException>(() =>
                pipeline.Review(result.Id, "coach", true, "Accepted", "Must fail"));
        }
        using var reopened = new StateStore(directory);
        Assert.Equal("Failed", reopened.Read(state => state.Investigations.Single().Status));
        Assert.Single(reopened.Read(state => state.Investigations.Single().Stages));
    }

    /// <summary>Rejects missing feature experiments rather than accepting a polished but unusable report.</summary>
    [Fact]
    public void FeatureStageRequiresValidationPlanAndCaveats()
    {
        var report = RecordingAgent.Report(3);
        Assert.Throws<InvalidDataException>(() => Pipeline.ValidateReport(3,
            report with { Hypotheses = [] }, Evidence()));
        Assert.Throws<InvalidDataException>(() => Pipeline.ValidateReport(3,
            report with { Caveats = [] }, Evidence()));
    }

    /// <summary>Lockout persists across process lifetime and resets only after expiry or successful login.</summary>
    [Fact]
    public void LockoutSurvivesRestart()
    {
        var now = DateTimeOffset.UtcNow;
        using (var store = new StateStore(directory))
        {
            var accounts = new AccountService(store);
            accounts.Initialize(Configuration());
            for (var index = 0; index < 5; index++)
                Assert.Null(accounts.Authenticate("participant", "incorrect", now));
            Assert.Null(accounts.Authenticate("participant", "test-participant", now));
        }
        using var reopened = new StateStore(directory);
        var service = new AccountService(reopened);
        Assert.Null(service.Authenticate("participant", "test-participant", now));
        Assert.NotNull(service.Authenticate("participant", "test-participant", now.AddMinutes(16)));
    }

    /// <summary>An interrupted case cannot become an apparently completed recommendation after restart.</summary>
    [Fact]
    public void InterruptedCasesBecomeExplicitFailures()
    {
        using var store = new StateStore(directory);
        store.Transact(database => (database with
        {
            Investigations = [new(1, "participant", "Investigate.", Evidence(), "Running", [], null, null,
                DateTimeOffset.UtcNow)]
        }, true));
        store.RecoverInterrupted();
        Assert.Equal("Failed", store.Read(database => database.Investigations[0].Status));
    }

    internal static AttendanceDay[] Fixture() => JsonSerializer.Deserialize<AttendanceDay[]>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "attendance.json")), ContractJson.Options)!;

    internal static EvidencePacket Evidence() => Analytics.Build(Fixture(), new DateOnly(2026, 11, 18));

    internal static IConfiguration Configuration() => new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["Bootstrap:ParticipantHash"] = new PasswordHasher<string>().HashPassword("participant", "test-participant"),
        ["Bootstrap:CoachHash"] = new PasswordHasher<string>().HashPassword("coach", "test-coach")
    }).Build();

    /// <summary>Removes only this test's isolated, uniquely named temporary directory.</summary>
    public void Dispose()
    {
        if (Directory.Exists(directory)) Directory.Delete(directory, true);
    }
}

internal sealed class RecordingAgent : IAgentClient
{
    internal int BadStage { get; init; }
    internal List<int> Stages { get; } = [];
    internal List<string> Inputs { get; } = [];

    public Task<AgentResponse> InvokeAsync(int stage, string input, CancellationToken cancellationToken)
    {
        Stages.Add(stage);
        Inputs.Add(input);
        var report = Report(stage);
        if (stage == BadStage) report = report with { EvidenceIds = ["fabricated-source"] };
        return Task.FromResult(new AgentResponse("test-only-stage-" + stage, "1", "test-response-" + stage, report));
    }

    internal static AgentReport Report(int stage) => new(stage, "Test-only analytical finding.", ["metrics", "events"],
        stage >= 3 ? [new("Event type", "Synthetic association, not causation.",
            "Compare temporal out-of-sample baseline and candidate errors.")] : [],
        ["Correlation is not causation. Statistical validation remains with a data scientist."]);
}
