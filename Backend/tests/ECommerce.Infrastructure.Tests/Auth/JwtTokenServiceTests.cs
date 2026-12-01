using System.IdentityModel.Tokens.Jwt;
using ECommerce.Domain.Entities;
using ECommerce.Domain.ValueObjects;
using ECommerce.Infrastructure.Auth;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Tests.Auth;

public class JwtTokenServiceTests
{
    [Fact]
    public void Generate_EmitsExpectedIssuerAudienceSubjectAndRole()
    {
        var user = User.CreateLocalUser(
            "Admin",
            Email.Create("admin@example.com"),
            "hash",
            UserRole.Admin);
        var options = new JwtOptions
        {
            SecretKey = "unit-test-secret-key-that-is-long-enough",
            Issuer = "test-issuer",
            Audience = "test-audience",
            ExpirationDays = 1
        };
        var service = new JwtTokenService(Options.Create(options));

        var encodedToken = service.Generate(user);
        var token = new JwtSecurityTokenHandler().ReadJwtToken(encodedToken);

        Assert.Equal(options.Issuer, token.Issuer);
        Assert.Contains(options.Audience, token.Audiences);
        Assert.Equal(user.Id.ToString(), token.Subject);
        Assert.Equal(UserRole.Admin.ToString(), token.Claims.Single(claim => claim.Type == "role").Value);
        Assert.True(token.ValidTo > DateTime.UtcNow);
    }
}
