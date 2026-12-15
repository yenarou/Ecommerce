using ECommerce.Application.DTOs.Requests;
using ECommerce.Application.UseCases.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class EmailAuthController(
    RegisterWithEmailUseCase registerUseCase,
    LoginWithEmailUseCase loginUseCase,
    LoginAdminUseCase adminLoginUseCase,
    VerifyEmailUseCase verifyEmailUseCase,
    ResendVerificationEmailUseCase resendVerificationUseCase)
    : ControllerBase
{
    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register(RegisterWithEmailRequest request)
    {
        var response = await registerUseCase.Execute(request);
        return StatusCode(201, response);
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(LoginEmailRequest request)
    {
        var authResponse = await loginUseCase.Execute(request);
        return Ok(authResponse);
    }

    [HttpPost("verify-email")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> VerifyEmail(VerifyEmailRequest request)
    {
        await verifyEmailUseCase.Execute(request.Token);
        return Ok(new { message = "Tu correo quedó verificado. Ya puedes iniciar sesión." });
    }

    [HttpPost("resend-verification")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResendVerification(ResendVerificationRequest request)
    {
        await resendVerificationUseCase.Execute(request.Email);
        return Ok(new
        {
            message = "Si la cuenta existe y sigue pendiente, te enviamos un nuevo enlace de verificación."
        });
    }

    //admin
    [HttpPost("admin/login")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> AdminLogin(LoginEmailRequest request)
    {
        var authResponse = await adminLoginUseCase.Execute(request.Email, request.Password);
        return Ok(authResponse);
    }
}
