using System.Net.Http.Headers;
using System.Net.Http.Json;
using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Billing;

/// <summary>
/// Connects to a trusted integration service that maps this normalized contract to a PAC.
/// The service must honor Idempotency-Key to prevent duplicate stamping on retries.
/// </summary>
public sealed class HttpCfdiAdapter(HttpClient httpClient, IOptions<CfdiOptions> options) : ICfdiAdapter
{
    public async Task<CfdiIssueResult> IssueAsync(CfdiIssueRequest request, CancellationToken cancellationToken = default)
    {
        var configuration = options.Value;
        if (!Uri.TryCreate(configuration.Endpoint, UriKind.Absolute, out var endpoint)
            || endpoint.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException("Cfdi:Endpoint must be an absolute HTTPS URL when using the HTTP provider.");
        }

        if (string.IsNullOrWhiteSpace(configuration.ApiKey))
            throw new InvalidOperationException("Cfdi:ApiKey is required when using the HTTP provider.");

        httpClient.BaseAddress = new Uri(endpoint.AbsoluteUri.TrimEnd('/') + "/");
        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", configuration.ApiKey);

        using var message = new HttpRequestMessage(HttpMethod.Post, "issue")
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.TryAddWithoutValidation("Idempotency-Key", request.IdempotencyKey);

        using var response = await httpClient.SendAsync(message, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"CFDI provider returned HTTP {(int)response.StatusCode}.");

        var result = await response.Content.ReadFromJsonAsync<CfdiIssueResult>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("CFDI provider returned an empty response.");

        if (result.IsSimulation)
            throw new InvalidOperationException("The configured HTTP CFDI provider returned a simulated result.");

        return result with { Provider = string.IsNullOrWhiteSpace(result.Provider) ? "PAC" : result.Provider };
    }
}
