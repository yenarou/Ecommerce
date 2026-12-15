using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces;

public interface IAccountEmailSender
{
    Task SendVerificationEmail(User user, string verificationToken);
}
