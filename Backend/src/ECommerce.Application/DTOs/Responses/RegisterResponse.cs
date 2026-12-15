namespace ECommerce.Application.DTOs.Responses;

public record RegisterResponse(
    Guid UserId,
    string Email,
    bool RequiresEmailVerification,
    string Message
);
