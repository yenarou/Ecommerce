using ECommerce.Infrastructure.Auth;

namespace ECommerce.Infrastructure.Tests.Auth;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_ProducesNonPlaintextValueThatCanBeVerified()
    {
        const string password = "correct horse battery staple";
        var passwordHasher = new PasswordHasher();

        var hash = passwordHasher.Hash(password);

        Assert.NotEqual(password, hash);
        Assert.True(passwordHasher.Verify(password, hash));
        Assert.False(passwordHasher.Verify("another password", hash));
    }
}
