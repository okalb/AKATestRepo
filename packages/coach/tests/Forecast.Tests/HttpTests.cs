using System.Net;
using System.Text.RegularExpressions;
using Forecast.Web.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Configuration;

namespace Forecast.Tests;

/// <summary>Exercises actual Razor HTTP authentication, CSRF, ownership and review enforcement.</summary>
public sealed class HttpTests
{
    /// <summary>Anonymous access redirects, login is antiforgery protected, and logout requires POST.</summary>
    [Fact]
    public async Task AuthenticationAndCsrfAreEnforced()
    {
        using var factory = new TestApplication();
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        var anonymous = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.Redirect, anonymous.StatusCode);
        Assert.Contains("/Login", anonymous.Headers.Location!.ToString());
        var noCsrf = await client.PostAsync("/Login", new FormUrlEncodedContent(
            new Dictionary<string, string> { ["Username"] = "participant", ["Password"] = "test-participant" }));
        Assert.Equal(HttpStatusCode.BadRequest, noCsrf.StatusCode);
        await Login(client, "participant", "test-participant");
        var dashboard = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
        Assert.Contains("730 daily observations", await dashboard.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await client.GetAsync("/Logout")).StatusCode);
        var token = Token(await dashboard.Content.ReadAsStringAsync());
        var logout = await client.PostAsync("/Logout", Form(token));
        Assert.Equal(HttpStatusCode.Redirect, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await client.GetAsync("/")).StatusCode);
    }

    /// <summary>The full app sequence is locally testable without portraying test doubles as live Foundry proof.</summary>
    [Fact]
    public async Task ParticipantCannotReviewAndCoachCanRecordReview()
    {
        using var factory = new TestApplication();
        using var participant = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        await Login(participant, "participant", "test-participant");
        var home = await participant.GetStringAsync("/");
        var started = await participant.PostAsync("/", Form(Token(home),
            ("Date", "2026-11-18"), ("Question", "Investigate synthetic attendance.")));
        Assert.Equal(HttpStatusCode.Redirect, started.StatusCode);
        var location = started.Headers.Location!.ToString();
        var report = await participant.GetStringAsync(location);
        Assert.Contains("Awaiting review", report);
        Assert.Contains("4 of 4 stages", report);
        var denied = await participant.PostAsync(location, Form(Token(report),
            ("Decision", "Accepted"), ("Notes", "Unauthorized attempt")));
        Assert.Equal(HttpStatusCode.Redirect, denied.StatusCode);
        Assert.Contains("/Denied", denied.Headers.Location!.ToString());

        using var coach = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        await Login(coach, "coach", "test-coach");
        var coachReport = await coach.GetStringAsync(location);
        var review = await coach.PostAsync(location, Form(Token(coachReport),
            ("Decision", "Accepted"), ("Notes", "Run time-ordered out-of-sample validation.")));
        Assert.Equal(HttpStatusCode.Redirect, review.StatusCode);
        Assert.Contains("Reviewed", await coach.GetStringAsync(location));

        var store = factory.Services.GetRequiredService<StateStore>();
        store.Transact(database => (database with
        {
            Investigations = database.Investigations.Add(database.Investigations[0] with { Id = 2, Owner = "other" })
        }, true));
        var other = await participant.GetAsync("/Investigation?id=2");
        Assert.Equal(HttpStatusCode.Redirect, other.StatusCode);
        Assert.Contains("/Denied", other.Headers.Location!.ToString());
    }

    private static async Task Login(HttpClient client, string username, string password)
    {
        var page = await client.GetAsync("/Login");
        var result = await client.PostAsync("/Login", Form(Token(await page.Content.ReadAsStringAsync()),
            ("Username", username), ("Password", password)));
        Assert.Equal(HttpStatusCode.Redirect, result.StatusCode);
        var cookie = string.Join(";", result.Headers.GetValues("Set-Cookie"));
        Assert.Contains("secure", cookie.ToLowerInvariant());
        Assert.Contains("httponly", cookie.ToLowerInvariant());
    }

    private static string Token(string html) => WebUtility.HtmlDecode(
        Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value);

    private static FormUrlEncodedContent Form(string token, params (string Key, string Value)[] fields) =>
        new(fields.Select(field => new KeyValuePair<string, string>(field.Key, field.Value))
            .Append(new("__RequestVerificationToken", token)));
}

internal sealed class TestApplication : WebApplicationFactory<Program>
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "forecast-http-" + Guid.NewGuid().ToString("N"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("DataPath", directory);
        foreach (var item in InvestigationTests.Configuration().AsEnumerable())
            if (item.Value is not null) builder.UseSetting(item.Key, item.Value);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IAgentClient>();
            services.AddSingleton<IAgentClient, RecordingAgent>();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && Directory.Exists(directory)) Directory.Delete(directory, true);
    }
}
