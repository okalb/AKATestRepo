using System.Collections.Immutable;
using Forecast.Web.Models;

namespace Forecast.Web.Services;

/// <summary>Computes authoritative arithmetic and bounded historical evidence without model arithmetic.</summary>
public static class Analytics
{
    /// <summary>Calculates forecast-relative variance and actual-relative APE without rounding threshold decisions.</summary>
    public static Variance Calculate(int forecast, int? actual)
    {
        if (forecast <= 0 || actual is null || actual < 0)
            throw new InvalidDataException("A positive forecast and nonnegative actual attendance are required.");
        var difference = checked(actual.Value - forecast);
        var percent = difference * 100m / forecast;
        return new(difference, percent, actual == 0 ? null : Math.Abs(difference) * 100m / actual,
            Math.Abs(percent) >= 10m && Math.Abs(difference) >= 2000);
    }

    /// <summary>Grounds the selected date using only earlier observations and declared comparison rules.</summary>
    public static EvidencePacket Build(IReadOnlyList<AttendanceDay> days, DateOnly date)
    {
        if (days.Select(day => day.Date).Distinct().Count() != days.Count)
            throw new InvalidDataException("Duplicate attendance dates are not allowed.");
        var target = days.SingleOrDefault(day => day.Date == date)
            ?? throw new InvalidDataException("The selected date is not in the synthetic dataset.");
        if (target.ForecastIssuedAt >= new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero))
            throw new InvalidDataException("The forecast snapshot must precede the target date.");
        var history = days.Where(day => day.Date < date && day.Actual is >= 0 && day.Forecast > 0).ToArray();
        var comparisons = new[]
        {
            Compare(history, "events", "special events", day => day.EventType != "None"),
            Compare(history, "weather", "unexpected weather", day =>
                day.ActualWeather is not null && day.ForecastWeather != day.ActualWeather,
                day => day.ActualWeather is not null),
            Compare(history, "holidays", "holiday periods", day => day.Holiday),
            Compare(history, "hours", "extended planned operating hours", day => day.PlannedHours > 12)
        }.ToImmutableArray();
        return new(target, Calculate(target.Forecast, target.Actual), history.Length, comparisons,
            new[] { $"day-{target.Id}", "metrics", "history-window" }
                .Concat(comparisons.Select(item => item.EvidenceId)).ToImmutableArray());
    }

    private static Comparison Compare(
        AttendanceDay[] history, string id, string factor, Func<AttendanceDay, bool> predicate,
        Func<AttendanceDay, bool>? eligible = null)
    {
        var usable = history.Where(eligible ?? (_ => true)).ToArray();
        var samples = usable.Where(predicate).ToArray();
        var controls = usable.Where(day => !predicate(day)).ToArray();
        var values = samples.Select(day => Calculate(day.Forecast, day.Actual).ForecastRelativePercent).ToArray();
        var baseline = controls.Select(day => Calculate(day.Forecast, day.Actual).ForecastRelativePercent).ToArray();
        var enough = samples.Length >= 5 && controls.Length >= 5;
        var standardError = enough
            ? (decimal)Math.Sqrt((double)(VarianceOf(values) / values.Length + VarianceOf(baseline) / baseline.Length))
            : (decimal?)null;
        return new(id, factor, samples.Length, controls.Length,
            values.Length == 0 ? null : values.Average(), baseline.Length == 0 ? null : baseline.Average(),
            standardError, enough ? "Descriptive association only; confounding remains." : "Insufficient evidence.",
            samples.Take(3).Concat(controls.Take(3)).Select(day => day.Id).ToImmutableArray());
    }

    private static decimal VarianceOf(decimal[] values)
    {
        var average = values.Average();
        return values.Sum(value => (value - average) * (value - average)) / (values.Length - 1);
    }
}
