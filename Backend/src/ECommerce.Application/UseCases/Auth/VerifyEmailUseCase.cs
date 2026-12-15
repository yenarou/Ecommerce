using ECommerce.Application.Services;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Repositories;

namespace ECommerce.Application.UseCases.Auth;

public class VerifyEmailUseCase(IUserRepository userRepository)
{
    public async Task Execute(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidEmailVerificationTokenException();

        var tokenHash = EmailVerificationTokens.Hash(token);
        var user = await userRepository.GetByEmailVerificationTokenHash(tokenHash);

        if (user is null || !user.HasValidEmailVerificationToken(tokenHash, DateTime.UtcNow))
            throw new InvalidEmailVerificationTokenException();

        user.MarkEmailVerified();
        await userRepository.Save(user);
    }
}
