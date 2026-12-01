using System.Net;
using System.Text;
using ECommerce.Infrastructure.Auth;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Tests.Auth;

public class GoogleAuthServiceTests
{
    [Fact]
    public async Task ExchangeAuthorizationCodeAsync_PostsFormAndMapsTokens()
    {
        var handler = new RecordingHttpMessageHandler(_ =>
            JsonResponse(
                HttpStatusCode.OK,
                """{"access_token":"access","refresh_token":"refresh","expires_in":3600}"""));
        var service = CreateService(handler);

        var tokens = await service.ExchangeAuthorizationCodeAsync("auth code", "https://app.example/callback");

        Assert.Equal("access", tokens.AccessToken);
        Assert.Equal("refresh", tokens.RefreshToken);
        Assert.Equal(3600, tokens.ExpiresIn);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Contains("code=auth+code", handler.RequestBody);
        Assert.Contains("client_id=test-client", handler.RequestBody);
        Assert.Contains("redirect_uri=https%3A%2F%2Fapp.example%2Fcallback", handler.RequestBody);
    }

    [Fact]
    public async Task GetUserInfoAsync_SendsBearerTokenAndMapsUser()
    {
        var handler = new RecordingHttpMessageHandler(_ =>
            JsonResponse(
                HttpStatusCode.OK,
                """{"sub":"google-id","email":"person@example.com","name":"Person","email_verified":true}"""));
        var service = CreateService(handler);

        var user = await service.GetUserInfoAsync("access-token");

        Assert.Equal("google-id", user.GoogleId);
        Assert.Equal("person@example.com", user.Email);
        Assert.Equal("Person", user.Username);
        Assert.True(user.EmailVerified);
        Assert.Equal(HttpMethod.Get, handler.Method);
        Assert.Equal("Bearer access-token", handler.Authorization);
    }

    [Fact]
    public async Task ExchangeAuthorizationCodeAsync_WhenProviderReturnsError_Throws()
    {
        var handler = new RecordingHttpMessageHandler(_ =>
            JsonResponse(HttpStatusCode.BadRequest, """{"error":"invalid_grant"}"""));
        var service = CreateService(handler);

        await Assert.ThrowsAsync<Exception>(() =>
            service.ExchangeAuthorizationCodeAsync("invalid-code"));
    }

    private static GoogleAuthService CreateService(RecordingHttpMessageHandler handler)
    {
        var options = Options.Create(new GoogleOptions
        {
            ClientId = "test-client",
            ClientSecret = "test-secret",
            WebRedirectUri = "https://app.example/default-callback"
        });
        return new GoogleAuthService(new HttpClient(handler), options);
    }

    private static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, string json) =>
        new(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private sealed class RecordingHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        public HttpMethod? Method { get; private set; }
        public string? Authorization { get; private set; }
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Method = request.Method;
            Authorization = request.Headers.Authorization?.ToString();
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);

            return responseFactory(request);
        }
    }
}
