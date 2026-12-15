namespace ECommerce.Application.DTOs.Responses;

public record AuthResponse(
    string Token,
    Guid UserId,
    string Username,
    string rol = "client",
    string? Email = null,
    bool EmailVerified = true);
