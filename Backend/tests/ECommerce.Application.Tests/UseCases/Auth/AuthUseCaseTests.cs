using ECommerce.Application.DTOs;
using ECommerce.Application.DTOs.Requests;
using ECommerce.Application.Interfaces;
using ECommerce.Application.UseCases.Auth;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Moq;

namespace ECommerce.Application.Tests.UseCases.Auth;

public class AuthUseCaseTests
{
    [Fact]
    public async Task RegisterWithEmail_ValidRequestHashesAndSavesLocalUser()
    {
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var sender = new Mock<IAccountEmailSender>();
        users.Setup(repository => repository.GetByEmail("person@example.com")).ReturnsAsync((User?)null);
        hasher.Setup(service => service.Hash("password123")).Returns("hashed-password");
        User? savedUser = null;
        users.Setup(repository => repository.Save(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);
        sender.Setup(service => service.SendVerificationEmail(It.IsAny<User>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);
        var useCase = new RegisterWithEmailUseCase(hasher.Object, users.Object, sender.Object);

        var response = await useCase.Execute(
            new RegisterWithEmailRequest("Person", "person@example.com", "password123"));

        Assert.NotNull(savedUser);
        Assert.Equal("Person", savedUser!.Name);
        Assert.Equal("person@example.com", savedUser.Email.Value);
        Assert.Equal("hashed-password", savedUser.PasswordHash);
        Assert.Equal(AuthProvider.Local, savedUser.AuthProvider);
        Assert.False(savedUser.EmailVerified);
        Assert.False(string.IsNullOrWhiteSpace(savedUser.EmailVerificationTokenHash));
        Assert.True(response.RequiresEmailVerification);
        Assert.Equal("person@example.com", response.Email);
        users.Verify(repository => repository.Save(savedUser), Times.Once);
        sender.Verify(
            service => service.SendVerificationEmail(savedUser, It.IsAny<string>()),
            Times.Once);
    }

    [Theory]
    [InlineData("", "person@example.com")]
    [InlineData("short", "person@example.com")]
    [InlineData("password123", " ")]
    public async Task RegisterWithEmail_InvalidPasswordOrEmailRejectsBeforeSaving(
        string password,
        string email)
    {
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var useCase = new RegisterWithEmailUseCase(
            hasher.Object,
            users.Object,
            Mock.Of<IAccountEmailSender>());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            useCase.Execute(new RegisterWithEmailRequest("Person", email, password)));

        users.Verify(repository => repository.Save(It.IsAny<User>()), Times.Never);
        hasher.Verify(service => service.Hash(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task RegisterWithEmail_RejectsExistingEmail()
    {
        var existingUser = CreateLocalUser();
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByEmail(existingUser.Email.Value)).ReturnsAsync(existingUser);
        var useCase = new RegisterWithEmailUseCase(
            Mock.Of<IPasswordHasher>(),
            users.Object,
            Mock.Of<IAccountEmailSender>());

        await Assert.ThrowsAsync<EmailAlreadyRegisteredException>(() =>
            useCase.Execute(new RegisterWithEmailRequest(
                "Person",
                existingUser.Email.Value,
                "password123")));

        users.Verify(repository => repository.Save(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task LoginWithEmail_ValidCredentialsReturnsToken()
    {
        var user = CreateLocalUser();
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        users.Setup(repository => repository.GetByEmail(user.Email.Value)).ReturnsAsync(user);
        hasher.Setup(service => service.Verify("password123", "stored-hash")).Returns(true);
        tokens.Setup(service => service.Generate(user)).Returns("jwt");
        var useCase = new LoginWithEmailUseCase(hasher.Object, tokens.Object, users.Object);

        var response = await useCase.Execute(new LoginEmailRequest(user.Email.Value, "password123"));

        Assert.Equal("jwt", response.Token);
        Assert.Equal(user.Id, response.UserId);
        hasher.Verify(service => service.Verify("password123", "stored-hash"), Times.Once);
    }

    [Fact]
    public async Task LoginWithEmail_RejectsUnknownUserWrongPasswordAndGoogleAccount()
    {
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var useCase = new LoginWithEmailUseCase(
            hasher.Object,
            Mock.Of<ITokenService>(),
            users.Object);
        var email = "person@example.com";
        users.Setup(repository => repository.GetByEmail(email)).ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<UserNotFoundException>(() =>
            useCase.Execute(new LoginEmailRequest(email, "password123")));

        var localUser = CreateLocalUser();
        users.Setup(repository => repository.GetByEmail(email)).ReturnsAsync(localUser);
        hasher.Setup(service => service.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);
        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            useCase.Execute(new LoginEmailRequest(email, "wrong-password")));

        var googleUser = User.CreateGoogleUser(
            "Person",
            Email.Create(email),
            "google-id");
        users.Setup(repository => repository.GetByEmail(email)).ReturnsAsync(googleUser);
        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            useCase.Execute(new LoginEmailRequest(email, "password123")));
    }

    [Fact]
    public async Task LoginAdmin_RequiresAdminRoleAndValidLocalCredentials()
    {
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        var admin = User.CreateLocalUser(
            "Admin",
            Email.Create("admin@example.com"),
            "stored-hash",
            UserRole.Admin);
        admin.MarkEmailVerified();
        users.Setup(repository => repository.GetByEmail(admin.Email.Value)).ReturnsAsync(admin);
        hasher.Setup(service => service.Verify("password123", "stored-hash")).Returns(true);
        tokens.Setup(service => service.Generate(admin)).Returns("admin-jwt");
        var useCase = new LoginAdminUseCase(hasher.Object, tokens.Object, users.Object);

        var response = await useCase.Execute(admin.Email.Value, "password123");

        Assert.Equal("admin-jwt", response.Token);
        Assert.Equal(UserRole.Admin.ToString(), response.rol);
    }

    [Fact]
    public async Task LoginAdmin_RejectsUnverifiedAdminAccount()
    {
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var admin = User.CreateLocalUser(
            "Admin",
            Email.Create("admin@example.com"),
            "stored-hash",
            UserRole.Admin);
        users.Setup(repository => repository.GetByEmail(admin.Email.Value)).ReturnsAsync(admin);
        hasher.Setup(service => service.Verify("password123", "stored-hash")).Returns(true);
        var useCase = new LoginAdminUseCase(
            hasher.Object,
            Mock.Of<ITokenService>(),
            users.Object);

        await Assert.ThrowsAsync<EmailNotVerifiedException>(() =>
            useCase.Execute(admin.Email.Value, "password123"));
    }

    [Fact]
    public async Task LoginAdmin_RejectsInvalidCredentialsAndNonAdminUser()
    {
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var email = "person@example.com";
        var useCase = new LoginAdminUseCase(
            hasher.Object,
            Mock.Of<ITokenService>(),
            users.Object);
        users.Setup(repository => repository.GetByEmail(email)).ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<InvalidCredentialsException>(() => useCase.Execute(email, "password123"));

        var customer = CreateLocalUser();
        users.Setup(repository => repository.GetByEmail(email)).ReturnsAsync(customer);
        hasher.Setup(service => service.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => useCase.Execute(email, "password123"));
    }

    [Fact]
    public async Task AuthenticateWithGoogle_CreatesNewUserAndIssuesToken()
    {
        var google = new Mock<IGoogleAuthService>();
        var users = new Mock<IUserRepository>();
        var tokens = new Mock<ITokenService>();
        google.Setup(service => service.ExchangeAuthorizationCodeAsync("code", "redirect"))
            .ReturnsAsync(new OAuthTokensDto("access", "refresh", 60));
        google.Setup(service => service.GetUserInfoAsync("access"))
            .ReturnsAsync(new GoogleUserInfo("google-id", "person@example.com", "Person", true));
        users.Setup(repository => repository.GetByGoogleId("google-id")).ReturnsAsync((User?)null);
        User? savedUser = null;
        users.Setup(repository => repository.Save(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);
        tokens.Setup(service => service.Generate(It.IsAny<User>())).Returns("jwt");
        var useCase = new AuthenticateWithGoogleUseCase(google.Object, users.Object, tokens.Object);

        var response = await useCase.Execute(new AuthenticateWithGoogleRequest("code", "redirect"));

        Assert.NotNull(savedUser);
        Assert.Equal(AuthProvider.Google, savedUser!.AuthProvider);
        Assert.Equal("google-id", savedUser.GoogleId);
        Assert.Equal("jwt", response.Token);
        google.Verify(service => service.ExchangeAuthorizationCodeAsync("code", "redirect"), Times.Once);
    }

    [Fact]
    public async Task AuthenticateWithGoogle_ReusesExistingUserWithoutSaving()
    {
        var existingUser = User.CreateGoogleUser(
            "Person",
            Email.Create("person@example.com"),
            "google-id");
        var google = new Mock<IGoogleAuthService>();
        var users = new Mock<IUserRepository>();
        var tokens = new Mock<ITokenService>();
        google.Setup(service => service.ExchangeAuthorizationCodeAsync("code", null))
            .ReturnsAsync(new OAuthTokensDto("access", "refresh", 60));
        google.Setup(service => service.GetUserInfoAsync("access"))
            .ReturnsAsync(new GoogleUserInfo("google-id", "person@example.com", "Person", true));
        users.Setup(repository => repository.GetByGoogleId("google-id")).ReturnsAsync(existingUser);
        tokens.Setup(service => service.Generate(existingUser)).Returns("jwt");
        var useCase = new AuthenticateWithGoogleUseCase(google.Object, users.Object, tokens.Object);

        var response = await useCase.Execute(new AuthenticateWithGoogleRequest("code", null));

        Assert.Equal(existingUser.Id, response.UserId);
        users.Verify(repository => repository.Save(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task AuthenticateWithGoogle_LinksVerifiedGoogleAccountToExistingLocalUser()
    {
        var existingUser = CreateLocalUser();
        var google = new Mock<IGoogleAuthService>();
        var users = new Mock<IUserRepository>();
        var tokens = new Mock<ITokenService>();
        google.Setup(service => service.ExchangeAuthorizationCodeAsync("code", "redirect"))
            .ReturnsAsync(new OAuthTokensDto("access", "refresh", 60));
        google.Setup(service => service.GetUserInfoAsync("access"))
            .ReturnsAsync(new GoogleUserInfo("google-id", existingUser.Email.Value, "Google Person", true));
        users.Setup(repository => repository.GetByGoogleId("google-id")).ReturnsAsync((User?)null);
        users.Setup(repository => repository.GetByEmail(existingUser.Email.Value)).ReturnsAsync(existingUser);
        users.Setup(repository => repository.Save(existingUser)).Returns(Task.CompletedTask);
        tokens.Setup(service => service.Generate(existingUser)).Returns("jwt");
        var useCase = new AuthenticateWithGoogleUseCase(google.Object, users.Object, tokens.Object);

        var response = await useCase.Execute(new AuthenticateWithGoogleRequest("code", "redirect"));

        Assert.Equal("google-id", existingUser.GoogleId);
        Assert.Equal(AuthProvider.Local, existingUser.AuthProvider);
        Assert.Equal("stored-hash", existingUser.PasswordHash);
        Assert.Equal(existingUser.Id, response.UserId);
        users.Verify(repository => repository.Save(existingUser), Times.Once);
    }

    [Fact]
    public async Task AuthenticateWithGoogle_RejectsUnverifiedEmail()
    {
        var google = new Mock<IGoogleAuthService>();
        var users = new Mock<IUserRepository>();
        google.Setup(service => service.ExchangeAuthorizationCodeAsync("code", "redirect"))
            .ReturnsAsync(new OAuthTokensDto("access", "refresh", 60));
        google.Setup(service => service.GetUserInfoAsync("access"))
            .ReturnsAsync(new GoogleUserInfo("google-id", "person@example.com", "Person", false));
        var useCase = new AuthenticateWithGoogleUseCase(
            google.Object,
            users.Object,
            Mock.Of<ITokenService>());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            useCase.Execute(new AuthenticateWithGoogleRequest("code", "redirect")));

        users.Verify(repository => repository.Save(It.IsAny<User>()), Times.Never);
        users.Verify(repository => repository.GetByGoogleId(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginWithEmail_RejectsUnverifiedLocalAccount()
    {
        var user = User.CreateLocalUser(
            "Person",
            Email.Create("person@example.com"),
            "stored-hash");
        var users = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        users.Setup(repository => repository.GetByEmail(user.Email.Value)).ReturnsAsync(user);
        hasher.Setup(service => service.Verify("password123", "stored-hash")).Returns(true);
        var useCase = new LoginWithEmailUseCase(
            hasher.Object,
            Mock.Of<ITokenService>(),
            users.Object);

        await Assert.ThrowsAsync<EmailNotVerifiedException>(() =>
            useCase.Execute(new LoginEmailRequest(user.Email.Value, "password123")));
    }

    [Fact]
    public async Task VerifyEmail_MarksUserAsVerifiedAndClearsTheToken()
    {
        var user = User.CreateLocalUser(
            "Person",
            Email.Create("person@example.com"),
            "stored-hash");
        var token = "verification-token";
        user.SetEmailVerificationToken(
            ECommerce.Application.Services.EmailVerificationTokens.Hash(token),
            DateTime.UtcNow.AddHours(1));
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByEmailVerificationTokenHash(It.IsAny<string>()))
            .ReturnsAsync(user);
        var useCase = new VerifyEmailUseCase(users.Object);

        await useCase.Execute(token);

        Assert.True(user.EmailVerified);
        Assert.Null(user.EmailVerificationTokenHash);
        Assert.Null(user.EmailVerificationTokenExpiresAt);
        users.Verify(repository => repository.Save(user), Times.Once);
    }

    [Fact]
    public async Task VerifyEmail_RejectsExpiredOrUnknownTokens()
    {
        var user = User.CreateLocalUser(
            "Person",
            Email.Create("person@example.com"),
            "stored-hash");
        user.SetEmailVerificationToken(
            ECommerce.Application.Services.EmailVerificationTokens.Hash("old-token"),
            DateTime.UtcNow.AddMinutes(-1));
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByEmailVerificationTokenHash(It.IsAny<string>()))
            .ReturnsAsync(user);
        var useCase = new VerifyEmailUseCase(users.Object);

        await Assert.ThrowsAsync<InvalidEmailVerificationTokenException>(() =>
            useCase.Execute("old-token"));
        await Assert.ThrowsAsync<InvalidEmailVerificationTokenException>(() =>
            useCase.Execute(""));

        users.Verify(repository => repository.Save(It.IsAny<User>()), Times.Never);
    }

    private static User CreateLocalUser()
    {
        var user = User.CreateLocalUser(
            "Person",
            Email.Create("person@example.com"),
            "stored-hash");
        user.MarkEmailVerified();
        return user;
    }
}
