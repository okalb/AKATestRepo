using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Azure.Core;
using Forecast.Web.Models;

namespace Forecast.Web.Services;

/// <summary>A real named/versioned Foundry prompt-agent response.</summary>
public sealed record AgentResponse(string AgentName, string AgentVersion, string ResponseId, AgentReport Report);

/// <summary>Invokes a single fixed stage; a test double is permitted only in the test assembly.</summary>
public interface IAgentClient
{
    /// <summary>Runs a pinned agent version on the serialized evidence and prior findings.</summary>
    Task<AgentResponse> InvokeAsync(int stage, string input, CancellationToken cancellationToken);
}

/// <summary>Calls the current documented project Responses API using Entra bearer authentication.</summary>
public sealed class FoundryClient(HttpClient client, TokenCredential credential, IConfiguration configuration) : IAgentClient
{
    /// <summary>Requires a configured project and explicit pinned version; never falls back to model-only generation.</summary>
    public async Task<AgentResponse> InvokeAsync(int stage, string input, CancellationToken cancellationToken)
    {
        var endpoint = configuration["Foundry:Endpoint"]
            ?? throw new InvalidDataException("Foundry project endpoint has not been installed.");
        var name = configuration[$"Foundry:Agents:{stage}:Name"]
            ?? throw new InvalidDataException($"Agent stage {stage} has not been installed.");
        var version = configuration[$"Foundry:Agents:{stage}:Version"]
            ?? throw new InvalidDataException($"Agent stage {stage} has no pinned version.");
        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) || uri.Scheme != "https")
            throw new InvalidDataException("Foundry project endpoint must be an absolute HTTPS URI.");
        var token = await credential.GetTokenAsync(
            new TokenRequestContext(["https://ai.azure.com/.default"]), cancellationToken);
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint.TrimEnd('/') + "/openai/v1/responses");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
        request.Content = JsonContent.Create(new
        {
            input,
            agent_reference = new { name, version, type = "agent_reference" },
            max_output_tokens = 2000,
            store = true
        });
        using var response = await client.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Foundry stage {stage} returned HTTP {(int)response.StatusCode}.",
                null, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("status", out var status) ||
            status.ValueKind != JsonValueKind.String || status.GetString() != "completed")
            throw new InvalidDataException("Foundry response is incomplete or failed; no handoff was accepted.");
        if (!root.TryGetProperty("output", out var output) || output.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("Foundry returned no response output array.");
        var text = new StringBuilder();
        foreach (var item in output.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("type", out var type) ||
                type.ValueKind != JsonValueKind.String)
                throw new InvalidDataException("Foundry returned a malformed output item.");
            if (type.GetString() != "message") continue;
            if (!item.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
                throw new InvalidDataException("Foundry message contains no content array.");
            foreach (var part in content.EnumerateArray())
            {
                if (part.ValueKind != JsonValueKind.Object || !part.TryGetProperty("type", out var partType) ||
                    partType.ValueKind != JsonValueKind.String || partType.GetString() != "output_text" ||
                    !part.TryGetProperty("text", out var value) || value.ValueKind != JsonValueKind.String)
                    throw new InvalidDataException("Foundry refused the request or returned unsupported message content.");
                text.Append(value.GetString());
            }
        }
        var report = JsonSerializer.Deserialize<AgentReport>(text.ToString(), ContractJson.Options)
            ?? throw new InvalidDataException("Agent returned no structured findings.");
        if (!root.TryGetProperty("id", out var responseId) || responseId.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(responseId.GetString()))
            throw new InvalidDataException("Foundry response is missing its audit ID.");
        return new(name, version, responseId.GetString()!, report);
    }
}
