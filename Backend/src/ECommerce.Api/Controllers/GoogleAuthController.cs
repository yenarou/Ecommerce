using ECommerce.Application.DTOs.Requests;
using ECommerce.Application.UseCases.Auth;
using ECommerce.Infrastructure.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/v1/auth/google")]
public class GoogleAuthController(
    AuthenticateWithGoogleUseCase authenticateWithGoogleUseCase,
    IOptions<GoogleOptions> googleOptions) : ControllerBase
{
    private readonly GoogleOptions _googleOptions = googleOptions.Value;

    [HttpGet("callback")]
    public async Task<IActionResult> Callback(string code)
    {
        var authResponse =
            await authenticateWithGoogleUseCase.Execute(
                new AuthenticateWithGoogleRequest(
                    code,
                    _googleOptions.WebRedirectUri));

        var frontendCallback =
            $"{_googleOptions.ApiRedirectUri}" +
            $"?userId={Uri.EscapeDataString(authResponse.UserId.ToString())}" +
            $"&username={Uri.EscapeDataString(authResponse.Username)}" +
            $"#token={Uri.EscapeDataString(authResponse.Token)}";

        return Redirect(frontendCallback);
    }

    [HttpGet("url")]
    public IActionResult GetGoogleAuthUrl()
    {
        if (string.IsNullOrWhiteSpace(_googleOptions.ClientId) ||
            string.IsNullOrWhiteSpace(_googleOptions.ClientSecret) ||
            !Uri.TryCreate(_googleOptions.WebRedirectUri, UriKind.Absolute, out var webRedirectUri) ||
            !Uri.TryCreate(_googleOptions.ApiRedirectUri, UriKind.Absolute, out _))
        {
            return Problem(
                detail: "Configura ClientId, ClientSecret, WebRedirectUri y ApiRedirectUri para Google OAuth.",
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        var query = new Dictionary<string, string>
        {
            ["client_id"] = _googleOptions.ClientId,
            ["redirect_uri"] = webRedirectUri.AbsoluteUri,
            ["response_type"] = "code",
            ["scope"] = "openid email profile"
        };
        var queryString = string.Join(
            "&",
            query.Select(parameter =>
                $"{Uri.EscapeDataString(parameter.Key)}={Uri.EscapeDataString(parameter.Value)}"));
        var url = $"https://accounts.google.com/o/oauth2/v2/auth?{queryString}";

        return Ok(new { url });
    }
}