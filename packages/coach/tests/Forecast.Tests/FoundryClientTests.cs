using System.Net;
using System.Text;
using System.Text.Json;
using Azure.Core;
using Forecast.Web.Services;
using Microsoft.Extensions.Configuration;

namespace Forecast.Tests;

/// <summary>Checks the real adapter's request shape and explicit failure behavior using an isolated HTTP transport.</summary>
public sealed class FoundryClientTests
{
    /// <summary>Ensures invocation names a pinned agent version and uses the project Responses endpoint and bearer scope.</summary>
    [Fact]
    public async Task SendsVersionedAgentReferenceAndParsesStructuredReport()
    {
        var report = JsonSerializer.Serialize(RecordingAgent.Report(1), Forecast.Web.Models.ContractJson.Options);
        var body = JsonSerializer.Serialize(new
        {
            id = "test-response", status = "completed",
            output = new[] { new { type = "message", content = new[] { new { type = "output_text", text = report } } } }
        });
        using var handler = new Transport(HttpStatusCode.OK, body);
        using var http = new HttpClient(handler);
        var credentials = new TestCredential();
        var adapter = new FoundryClient(http, credentials, Configuration());
        var response = await adapter.InvokeAsync(1, "test-input", default);
        Assert.Equal("test-response", response.ResponseId);
        Assert.Equal("7", response.AgentVersion);
        Assert.Equal("https://test.services.ai.azure.com/api/projects/test/openai/v1/responses", handler.Uri!.ToString());
        using var request = JsonDocument.Parse(handler.Body!);
        Assert.Equal("7", request.RootElement.GetProperty("agent_reference").GetProperty("version").GetString());
        Assert.Equal(2000, request.RootElement.GetProperty("max_output_tokens").GetInt32());
        Assert.Equal("https://ai.azure.com/.default", Assert.Single(credentials.Scopes!));
    }

    /// <summary>An HTTP denial, incomplete result or missing configuration cannot become a successful agent report.</summary>
    [Fact]
    public async Task DeniedIncompleteAndUnconfiguredCallsFailExplicitly()
    {
        using var denied = new HttpClient(new Transport(HttpStatusCode.Forbidden, "{}"));
        var adapter = new FoundryClient(denied, new TestCredential(), Configuration());
        await Assert.ThrowsAsync<HttpRequestException>(() => adapter.InvokeAsync(1, "input", default));
        using var incomplete = new HttpClient(new Transport(HttpStatusCode.OK, """{"status":"incomplete"}"""));
        await Assert.ThrowsAsync<InvalidDataException>(() =>
            new FoundryClient(incomplete, new TestCredential(), Configuration()).InvokeAsync(1, "input", default));
        await Assert.ThrowsAsync<InvalidDataException>(() =>
            new FoundryClient(incomplete, new TestCredential(), new ConfigurationBuilder().Build())
                .InvokeAsync(1, "input", default));
    }

    /// <summary>Malformed transport envelopes and refusal content fail before a later specialist can be invoked.</summary>
    [Theory]
    [InlineData("""{"status":"completed","output":null}""")]
    [InlineData("""{"status":"completed","output":[{"type":"message","content":null}]}""")]
    [InlineData("""{"status":"completed","output":[{"type":"message","content":[{"type":"refusal","refusal":"No"}]}]}""")]
    public async Task MalformedResponseFailsAsInvalidEvidence(string body)
    {
        using var http = new HttpClient(new Transport(HttpStatusCode.OK, body));
        await Assert.ThrowsAsync<InvalidDataException>(() =>
            new FoundryClient(http, new TestCredential(), Configuration()).InvokeAsync(1, "input", default));
    }

    private static IConfiguration Configuration() => new ConfigurationBuilder().AddInMemoryCollection(
        new Dictionary<string, string?>
        {
            ["Foundry:Endpoint"] = "https://test.services.ai.azure.com/api/projects/test",
            ["Foundry:Agents:1:Name"] = "test-variance",
            ["Foundry:Agents:1:Version"] = "7"
        }).Build();

    private sealed class TestCredential : TokenCredential
    {
        internal string[]? Scopes { get; private set; }
        public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken)
        {
            Scopes = requestContext.Scopes;
            return new("test-only-not-an-azure-token", DateTimeOffset.UtcNow.AddMinutes(5));
        }

        public override ValueTask<AccessToken> GetTokenAsync(
            TokenRequestContext requestContext, CancellationToken cancellationToken) =>
            ValueTask.FromResult(GetToken(requestContext, cancellationToken));
    }

    private sealed class Transport(HttpStatusCode status, string response) : HttpMessageHandler
    {
        internal Uri? Uri { get; private set; }
        internal string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Uri = request.RequestUri;
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);
            Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
            return new(status) { Content = new StringContent(response, Encoding.UTF8, "application/json") };
        }
    }
}
