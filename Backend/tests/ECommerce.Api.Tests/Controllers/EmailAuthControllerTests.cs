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
    public async Task Register_ReturnsCreatedWithVerificationInstructions()
    {
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var sender = new Mock<IAccountEmailSender>();
        users.Setup(repository => repository.GetByEmail("person@example.com")).ReturnsAsync((User?)null);
        hasher.Setup(service => service.Hash("password123")).Returns("hash");
        var controller = CreateController(users.Object, hasher.Object, sender.Object);

        var result = await controller.Register(
            new RegisterWithEmailRequest("Person", "person@example.com", "password123"));

        var response = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status201Created, response.StatusCode);
        Assert.Equal(true, GetProperty(response.Value, "RequiresEmailVerification"));
        Assert.Equal("person@example.com", GetProperty(response.Value, "Email"));
        sender.Verify(
            service => service.SendVerificationEmail(It.IsAny<User>(), It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task Login_ReturnsOkWithAuthResponse()
    {
        var user = User.CreateLocalUser(
            "Person",
            Email.Create("person@example.com"),
            "stored-hash");
        user.MarkEmailVerified();
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        users.Setup(repository => repository.GetByEmail(user.Email.Value)).ReturnsAsync(user);
        hasher.Setup(service => service.Verify("password123", "stored-hash")).Returns(true);
        tokens.Setup(service => service.Generate(user)).Returns("jwt");
        var controller = CreateController(
            users.Object,
            hasher.Object,
            Mock.Of<IAccountEmailSender>(),
            tokens.Object);

        var result = await controller.Login(new LoginEmailRequest(user.Email.Value, "password123"));

        var response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("jwt", GetProperty(response.Value, "Token"));
    }

    [Fact]
    public async Task VerifyEmail_ReturnsOkWhenTheTokenIsValid()
    {
        var user = User.CreateLocalUser(
            "Person",
            Email.Create("person@example.com"),
            "stored-hash");
        user.SetEmailVerificationToken(
            ECommerce.Application.Services.EmailVerificationTokens.Hash("token"),
            DateTime.UtcNow.AddHours(1));
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByEmailVerificationTokenHash(It.IsAny<string>()))
            .ReturnsAsync(user);
        var controller = CreateController(
            users.Object,
            Mock.Of<IPasswordHasher>(),
            Mock.Of<IAccountEmailSender>(),
            Mock.Of<ITokenService>());

        var result = await controller.VerifyEmail(new VerifyEmailRequest("token"));

        Assert.IsType<OkObjectResult>(result);
        Assert.True(user.EmailVerified);
    }

    private static EmailAuthController CreateController(
        IUserRepository users,
        IPasswordHasher hasher,
        IAccountEmailSender sender,
        ITokenService? tokens = null)
    {
        var tokenService = tokens ?? new Mock<ITokenService>().Object;
        return new EmailAuthController(
            new RegisterWithEmailUseCase(hasher, users, sender),
            new LoginWithEmailUseCase(hasher, tokenService, users),
            new LoginAdminUseCase(hasher, tokenService, users),
            new VerifyEmailUseCase(users),
            new ResendVerificationEmailUseCase(users, sender));
    }

    private static object? GetProperty(object? response, string propertyName) =>
        response?.GetType().GetProperty(propertyName)?.GetValue(response);
}
