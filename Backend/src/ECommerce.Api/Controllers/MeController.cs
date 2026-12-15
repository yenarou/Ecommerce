using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class MeController(IUserRepository userRepository) : ControllerBase
{
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var sub = User.FindFirst("sub")?.Value;
        if (!Guid.TryParse(sub, out var userId)) return Unauthorized();

        var user = await userRepository.GetById(userId);
        if (user is null) return Unauthorized();

        return Ok(new
        {
            userId = user.Id,
            username = user.Name,
            email = user.Email.Value,
            emailVerified = user.EmailVerified,
            receiveEmails = user.ReceiveEmails,
            rol = user.Role.ToString()
        });
    }

    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateAccountRequest request)
    {
        var sub = User.FindFirst("sub")?.Value;
        if (!Guid.TryParse(sub, out var userId)) return Unauthorized();

        var user = await userRepository.GetById(userId);
        if (user is null) return Unauthorized();

        user.UpdateProfile(request.Username.Trim(), user.Email);
        user.SetReceiveEmails(request.ReceiveEmails);
        await userRepository.Save(user);

        return Ok(new
        {
            userId = user.Id,
            username = user.Name,
            email = user.Email.Value,
            emailVerified = user.EmailVerified,
            receiveEmails = user.ReceiveEmails,
            rol = user.Role.ToString()
        });
    }

    [Authorize]
    [HttpDelete("me")]
    public async Task<IActionResult> DeleteMe()
    {
        var sub = User.FindFirst("sub")?.Value;
        if (!Guid.TryParse(sub, out var userId)) return Unauthorized();

        await userRepository.Delete(userId);
        return Ok(new { message = "Tu cuenta fue eliminada." });
    }
}

public record UpdateAccountRequest(string Username, bool ReceiveEmails);