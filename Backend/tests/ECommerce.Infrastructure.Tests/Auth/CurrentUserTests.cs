using System.Security.Claims;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using ECommerce.Infrastructure.Auth;
using FluentAssertions;
using Microsoft.AspNetCore.Http;

namespace ECommerce.Infrastructure.Tests.Auth;

public class CurrentUserTests
{
    [Fact]
    public async Task GetUserAsync_ShouldResolveJwtSubjectClaim()
    {
        var user = User.CreateLocalUser(
            "Test User",
            Email.Create("test@example.com"),
            "password-hash");
        var repository = new StubUserRepository(user);
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim("sub", user.Id.ToString())],
                "Bearer"))
        };
        var currentUser = new CurrentUser(
            new HttpContextAccessor { HttpContext = httpContext },
            repository);

        var result = await currentUser.GetUserAsync();

        result.Should().BeSameAs(user);
    }

    [Fact]
    public async Task GetUserAsync_ShouldResolveNameIdentifierWhenSubjectIsMissing()
    {
        var user = CreateUser();
        var currentUser = CreateCurrentUser(
            user,
            new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())],
                "Bearer")));

        var result = await currentUser.GetUserAsync();

        result.Should().BeSameAs(user);
    }

    [Fact]
    public async Task GetUserAsync_ShouldRejectMissingOrInvalidUserClaim()
    {
        var user = CreateUser();
        var noClaim = CreateCurrentUser(user, new ClaimsPrincipal(new ClaimsIdentity()));
        var invalidClaim = CreateCurrentUser(
            user,
            new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim("sub", "not-a-guid")],
                "Bearer")));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => noClaim.GetUserAsync());
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => invalidClaim.GetUserAsync());
    }

    [Fact]
    public async Task GetUserAsync_ShouldRejectUnknownUser()
    {
        var user = CreateUser();
        var missingUserId = Guid.NewGuid();
        var currentUser = CreateCurrentUser(
            user,
            new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim("sub", missingUserId.ToString())],
                "Bearer")));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => currentUser.GetUserAsync());
    }

    [Fact]
    public async Task GetUserAsync_CachesResolvedUserForCurrentInstance()
    {
        var user = CreateUser();
        var repository = new StubUserRepository(user);
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim("sub", user.Id.ToString())],
                "Bearer"))
        };
        var currentUser = new CurrentUser(
            new HttpContextAccessor { HttpContext = httpContext },
            repository);

        await currentUser.GetUserAsync();
        await currentUser.GetUserAsync();

        Assert.Equal(1, repository.GetByIdCallCount);
    }

    private static CurrentUser CreateCurrentUser(User user, ClaimsPrincipal principal)
    {
        var httpContext = new DefaultHttpContext { User = principal };
        return new CurrentUser(
            new HttpContextAccessor { HttpContext = httpContext },
            new StubUserRepository(user));
    }

    private static User CreateUser() =>
        User.CreateLocalUser(
            "Test User",
            Email.Create("test@example.com"),
            "password-hash");

    private sealed class StubUserRepository(User user) : IUserRepository
    {
        public int GetByIdCallCount { get; private set; }

        public Task<User?> GetById(Guid userId) =>
            ResolveById(userId);

        private Task<User?> ResolveById(Guid userId)
        {
            GetByIdCallCount++;
            return Task.FromResult<User?>(userId == user.Id ? user : null);
        }

        public Task<User?> GetByEmail(string email) =>
            throw new NotSupportedException();

        public Task<User?> GetByGoogleId(string googleId) =>
            throw new NotSupportedException();

        public Task<User?> GetByEmailVerificationTokenHash(string tokenHash) =>
            throw new NotSupportedException();

        public Task Save(User user) =>
            throw new NotSupportedException();

        public Task Delete(Guid userId) =>
            throw new NotSupportedException();
    }
}
