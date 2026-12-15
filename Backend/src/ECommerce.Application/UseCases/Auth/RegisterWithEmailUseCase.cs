using ECommerce.Application.DTOs.Requests;
using ECommerce.Application.DTOs.Responses;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.UseCases.Auth;

public class RegisterWithEmailUseCase(
    IPasswordHasher passwordHasher,
    IUserRepository userRepository,
    IAccountEmailSender accountEmailSender)
{
    public async Task<RegisterResponse> Execute(RegisterWithEmailRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            throw new ArgumentException("La contraseña debe tener al menos 6 caracteres.");
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("El correo electrónico es obligatorio.");
        var existingUser = await userRepository.GetByEmail(request.Email);
        if (existingUser != null) throw new EmailAlreadyRegisteredException(request.Email);

        var hashedPassword = passwordHasher.Hash(request.Password);
        var email = Email.Create(request.Email);
        var user = User.CreateLocalUser(request.Username, email, hashedPassword);

        var verificationToken = EmailVerificationTokens.Generate();
        user.SetEmailVerificationToken(
            EmailVerificationTokens.Hash(verificationToken),
            DateTime.UtcNow.Add(EmailVerificationTokens.Lifetime));

        await userRepository.Save(user);
        await accountEmailSender.SendVerificationEmail(user, verificationToken);

        return new RegisterResponse(
            user.Id,
            user.Email.Value,
            RequiresEmailVerification: true,
            Message: "Cuenta creada. Revisa tu correo para verificar tu cuenta antes de iniciar sesión."
        );
    }
}
