using System.Text.Json;
using Forecast.Web.Models;

namespace Forecast.Web.Services;

/// <summary>Loads the required deterministic synthetic fixture; missing or corrupt data is an explicit failure.</summary>
public sealed class SampleDataService(IWebHostEnvironment environment)
{
    private readonly Lazy<AttendanceDay[]> days = new(() =>
        JsonSerializer.Deserialize<AttendanceDay[]>(
            File.ReadAllText(Path.Combine(environment.ContentRootPath, "SeedData", "attendance.json")),
            ContractJson.Options) ?? throw new InvalidDataException("Attendance seed data is empty."));

    /// <summary>Returns the read-only source fixture.</summary>
    public IReadOnlyList<AttendanceDay> Days => Array.AsReadOnly(days.Value);
}
