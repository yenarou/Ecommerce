using System.Text.Json;
using ECommerce.Api.Controllers;
using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Application.UseCases.Auth;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using ECommerce.Infrastructure.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;

namespace ECommerce.Api.Tests.Controllers;

public class GoogleAuthControllerTests
{
    [Fact]
    public async Task Callback_ExchangesCodeAndRedirectsWithEscapedUserData()
    {
        var authService = new Mock<IGoogleAuthService>();
        var users = new Mock<IUserRepository>();
        var tokenService = new Mock<ITokenService>();
        authService.Setup(service => service.ExchangeAuthorizationCodeAsync("auth-code", "https://api.example/callback"))
            .ReturnsAsync(new OAuthTokensDto("access", "refresh", 60));
        authService.Setup(service => service.GetUserInfoAsync("access"))
            .ReturnsAsync(new GoogleUserInfo("google-id", "person@example.com", "Person & Co", true));
        users.Setup(repository => repository.GetByGoogleId("google-id")).ReturnsAsync((User?)null);
        User? savedUser = null;
        users.Setup(repository => repository.Save(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);
        tokenService.Setup(service => service.Generate(It.IsAny<User>())).Returns("jwt+/token");
        var controller = CreateController(authService.Object, users.Object, tokenService.Object);

        var result = await controller.Callback("auth-code");

        var redirect = Assert.IsType<RedirectResult>(result);
        Assert.Equal(
            $"https://frontend.example/callback?userId={Uri.EscapeDataString(savedUser!.Id.ToString())}" +
            "&username=Person%20%26%20Co#token=jwt%2B%2Ftoken",
            redirect.Url);
        authService.Verify(
            service => service.ExchangeAuthorizationCodeAsync("auth-code", "https://api.example/callback"),
            Times.Once);
    }

    [Fact]
    public void GetGoogleAuthUrl_ReturnsConfiguredOAuthUrl()
    {
        var controller = CreateController(
            Mock.Of<IGoogleAuthService>(),
            Mock.Of<IUserRepository>(),
            Mock.Of<ITokenService>());

        var result = Assert.IsType<OkObjectResult>(controller.GetGoogleAuthUrl());
        var response = JsonSerializer.SerializeToElement(result.Value);
        var url = response.GetProperty("url").GetString();

        Assert.Contains("client_id=test-client", url);
        Assert.Contains("redirect_uri=https%3A%2F%2Fapi.example%2Fcallback", url);
        Assert.Contains("response_type=code", url);
        Assert.Contains("scope=openid%20email%20profile", url);
    }

    [Fact]
    public void GetGoogleAuthUrl_WhenOAuthConfigurationIsMissing_ReturnsServiceUnavailable()
    {
        var controller = CreateController(
            Mock.Of<IGoogleAuthService>(),
            Mock.Of<IUserRepository>(),
            Mock.Of<ITokenService>(),
            new GoogleOptions());

        var result = Assert.IsType<ObjectResult>(controller.GetGoogleAuthUrl());

        Assert.Equal(StatusCodes.Status503ServiceUnavailable, result.StatusCode);
    }

    private static GoogleAuthController CreateController(
        IGoogleAuthService authService,
        IUserRepository users,
        ITokenService tokenService,
        GoogleOptions? options = null)
    {
        return new GoogleAuthController(
            new AuthenticateWithGoogleUseCase(authService, users, tokenService),
            Options.Create(options ?? new GoogleOptions
            {
                ClientId = "test-client",
                ClientSecret = "test-secret",
                WebRedirectUri = "https://api.example/callback",
                ApiRedirectUri = "https://frontend.example/callback"
            }));
    }
}
