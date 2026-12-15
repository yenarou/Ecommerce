using ECommerce.Application.Interfaces;
using ECommerce.Application.Services;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.UseCases.Auth;

public class ResendVerificationEmailUseCase(
    IUserRepository userRepository,
    IAccountEmailSender accountEmailSender)
{
    public async Task Execute(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return;

        var normalizedEmail = Email.Create(email);
        var user = await userRepository.GetByEmail(normalizedEmail.Value);

        // Respuesta genérica: no revelamos si la cuenta existe, ya está verificada
        // o pertenece a otro proveedor de autenticación.
        if (user is null || user.AuthProvider != AuthProvider.Local || user.EmailVerified)
            return;

        var verificationToken = EmailVerificationTokens.Generate();
        user.SetEmailVerificationToken(
            EmailVerificationTokens.Hash(verificationToken),
            DateTime.UtcNow.Add(EmailVerificationTokens.Lifetime));

        await userRepository.Save(user);
        await accountEmailSender.SendVerificationEmail(user, verificationToken);
    }
}
