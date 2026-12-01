using System.Net;
using System.Text;
using ECommerce.Infrastructure.Auth;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Tests.Auth;

public class GoogleTokenProviderTests
{
    [Fact]
    public async Task GetValidAccessTokenAsync_PostsRefreshTokenAndReturnsAccessToken()
    {
        var handler = new RecordingHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"access_token":"fresh-access-token"}""",
                    Encoding.UTF8,
                    "application/json")
            });
        var provider = new GoogleTokenProvider(
            new HttpClient(handler),
            Options.Create(new GoogleOptions
            {
                ClientId = "test-client",
                ClientSecret = "test-secret"
            }));

        var accessToken = await provider.GetValidAccessTokenAsync("refresh-token");

        Assert.Equal("fresh-access-token", accessToken);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Contains("refresh_token=refresh-token", handler.RequestBody);
        Assert.Contains("client_id=test-client", handler.RequestBody);
    }

    [Fact]
    public async Task GetValidAccessTokenAsync_WhenProviderReturnsFailure_Throws()
    {
        var handler = new RecordingHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.Unauthorized));
        var provider = new GoogleTokenProvider(
            new HttpClient(handler),
            Options.Create(new GoogleOptions
            {
                ClientId = "test-client",
                ClientSecret = "test-secret"
            }));

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            provider.GetValidAccessTokenAsync("refresh-token"));
    }

    private sealed class RecordingHttpMessageHandler(
        HttpResponseMessage response) : HttpMessageHandler
    {
        public HttpMethod? Method { get; private set; }
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Method = request.Method;
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return response;
        }
    }
}
