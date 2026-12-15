using ECommerce.Application.DTOs.Requests;
using ECommerce.Application.DTOs.Responses;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.UseCases.Auth;

public class AuthenticateWithGoogleUseCase(
    IGoogleAuthService googleAuthService,
    IUserRepository userRepository,
    ITokenService tokenService)
{
    public async Task<AuthResponse> Execute(AuthenticateWithGoogleRequest request)
    {
        var tokens =
            await googleAuthService.ExchangeAuthorizationCodeAsync(request.AuthorizationCode, request.RedirectUri);
        var userInfo = await googleAuthService.GetUserInfoAsync(tokens.AccessToken);
        if (!userInfo.EmailVerified)
            throw new UnauthorizedAccessException("Google account email is not verified.");

        var user = await userRepository.GetByGoogleId(userInfo.GoogleId);

        var email = Email.Create(userInfo.Email);

        if (user == null)
        {
            user = await userRepository.GetByEmail(email.Value);
            if (user is null)
            {
                user = User.CreateGoogleUser(userInfo.Username, email, userInfo.GoogleId);
            }
            else if (user.GoogleId is null)
            {
                user.LinkGoogleAccount(userInfo.GoogleId);
            }
            else
            {
                throw new EmailAlreadyRegisteredException(email.Value);
            }

            await userRepository.Save(user);
        }

        // Google ya confirmó la propiedad del correo, así que la cuenta queda verificada.
        if (!user.EmailVerified && user.GoogleId is not null)
        {
            user.MarkEmailVerified();
            await userRepository.Save(user);
        }

        var token = tokenService.Generate(user);
        return new AuthResponse(
            token,
            user.Id,
            user.Name,
            user.Role.ToString(),
            user.Email.Value,
            user.EmailVerified);
    }
}