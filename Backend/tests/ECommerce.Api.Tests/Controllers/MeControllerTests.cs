using System.Security.Claims;
using System.Text.Json;
using ECommerce.Api.Controllers;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ECommerce.Api.Tests.Controllers;

public class MeControllerTests
{
    [Fact]
    public async Task Me_WhenSubjectIsMissing_ReturnsUnauthorized()
    {
        var repository = new Mock<IUserRepository>();
        var controller = CreateController(repository, new ClaimsPrincipal(new ClaimsIdentity()));

        var result = await controller.Me();

        Assert.IsType<UnauthorizedResult>(result);
        repository.Verify(repo => repo.GetById(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Me_WhenSubjectIsNotGuid_ReturnsUnauthorized()
    {
        var repository = new Mock<IUserRepository>();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("sub", "invalid-id")],
            "Bearer"));
        var controller = CreateController(repository, principal);

        var result = await controller.Me();

        Assert.IsType<UnauthorizedResult>(result);
        repository.Verify(repo => repo.GetById(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Me_WhenUserDoesNotExist_ReturnsUnauthorized()
    {
        var userId = Guid.NewGuid();
        var repository = new Mock<IUserRepository>();
        repository.Setup(repo => repo.GetById(userId)).ReturnsAsync((User?)null);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("sub", userId.ToString())],
            "Bearer"));
        var controller = CreateController(repository, principal);

        var result = await controller.Me();

        Assert.IsType<UnauthorizedResult>(result);
        repository.Verify(repo => repo.GetById(userId), Times.Once);
    }

    [Fact]
    public async Task Me_WhenUserExists_ReturnsUserProfile()
    {
        var user = User.CreateLocalUser(
            "Test User",
            Email.Create("test@example.com"),
            "password-hash");
        var repository = new Mock<IUserRepository>();
        repository.Setup(repo => repo.GetById(user.Id)).ReturnsAsync(user);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("sub", user.Id.ToString())],
            "Bearer"));
        var controller = CreateController(repository, principal);

        var result = await controller.Me();

        var response = Assert.IsType<OkObjectResult>(result);
        var profile = JsonSerializer.SerializeToElement(response.Value);
        Assert.Equal(user.Id, profile.GetProperty("userId").GetGuid());
        Assert.Equal(user.Name, profile.GetProperty("username").GetString());
        Assert.Equal(user.Email.Value, profile.GetProperty("email").GetString());
        Assert.False(profile.GetProperty("emailVerified").GetBoolean());
    }

    private static MeController CreateController(
        Mock<IUserRepository> repository,
        ClaimsPrincipal principal)
    {
        var controller = new MeController(repository.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            }
        };

        return controller;
    }
}
