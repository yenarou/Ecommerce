using ECommerce.Api.Controllers;
using ECommerce.Application.DTOs.Requests;
using ECommerce.Application.Interfaces;
using ECommerce.Application.UseCases.Auth;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ECommerce.Api.Tests.Controllers;

public class EmailAuthControllerTests
{
    [Fact]
    public async Task Register_ReturnsCreatedWithAuthResponse()
    {
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        users.Setup(repository => repository.GetByEmail("person@example.com")).ReturnsAsync((User?)null);
        hasher.Setup(service => service.Hash("password123")).Returns("hash");
        tokens.Setup(service => service.Generate(It.IsAny<User>())).Returns("jwt");
        var controller = CreateController(users.Object, hasher.Object, tokens.Object);

        var result = await controller.Register(
            new RegisterWithEmailRequest("Person", "person@example.com", "password123"));

        var response = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status201Created, response.StatusCode);
        Assert.Equal("jwt", GetToken(response.Value));
    }

    [Fact]
    public async Task Login_ReturnsOkWithAuthResponse()
    {
        var user = User.CreateLocalUser(
            "Person",
            Email.Create("person@example.com"),
            "stored-hash");
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        users.Setup(repository => repository.GetByEmail(user.Email.Value)).ReturnsAsync(user);
        hasher.Setup(service => service.Verify("password123", "stored-hash")).Returns(true);
        tokens.Setup(service => service.Generate(user)).Returns("jwt");
        var controller = CreateController(users.Object, hasher.Object, tokens.Object);

        var result = await controller.Login(new LoginEmailRequest(user.Email.Value, "password123"));

        var response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("jwt", GetToken(response.Value));
    }

    private static EmailAuthController CreateController(
        IUserRepository users,
        IPasswordHasher hasher,
        ITokenService tokens)
    {
        return new EmailAuthController(
            new RegisterWithEmailUseCase(hasher, tokens, users),
            new LoginWithEmailUseCase(hasher, tokens, users),
            new LoginAdminUseCase(hasher, tokens, users));
    }

    private static string? GetToken(object? response) =>
        response?.GetType().GetProperty("Token")?.GetValue(response) as string;
}
