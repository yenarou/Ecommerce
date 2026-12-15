using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Notifications;

public class SendGridAccountEmailSender(
    HttpClient http,
    IOptions<SendGridOptions> options,
    ILogger<SendGridAccountEmailSender> logger) : IAccountEmailSender
{
    private readonly SendGridOptions _options = options.Value;

    public async Task SendVerificationEmail(User user, string verificationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey) || string.IsNullOrWhiteSpace(_options.FromEmail))
        {
            logger.LogInformation(
                "SendGrid sin configurar: no se envía la verificación de correo para {Email}.",
                user.Email.Value);
            return;
        }

        try
        {
            var baseUrl = _options.FrontendBaseUrl.TrimEnd('/');
            var link = $"{baseUrl}/verificar-correo?token={Uri.EscapeDataString(verificationToken)}";
            var body = new
            {
                personalizations = new[]
                {
                    new { to = new[] { new { email = user.Email.Value, name = user.Name } } }
                },
                from = new { email = _options.FromEmail, name = _options.FromName },
                subject = "Verifica tu correo · Hilo y Alma",
                content = new[] { new { type = "text/html", value = BuildHtml(user, link) } }
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_options.BaseUrl}/v3/mail/send");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
            request.Content = JsonContent.Create(body);

            using var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var text = await response.Content.ReadAsStringAsync();
                logger.LogWarning("SendGrid respondió {Status}: {Body}", (int)response.StatusCode, text);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "No se pudo enviar la verificación de correo a {Email}.", user.Email.Value);
        }
    }

    private static string BuildHtml(User user, string link)
    {
        static string E(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);

        return $@"
<div style=""font-family:Arial,sans-serif;max-width:560px;margin:auto;color:#2b2420"">
  <h1 style=""color:#8a2f3a"">Verifica tu correo</h1>
  <p>Hola {E(user.Name)},</p>
  <p>Gracias por crear tu cuenta en <strong>Hilo y Alma</strong>. Para activarla y poder iniciar sesión, confirma tu correo electrónico con el siguiente botón:</p>
  <p style=""margin:28px 0"">
    <a href=""{E(link)}"" style=""background:#8a2f3a;color:#fff;padding:12px 22px;border-radius:4px;text-decoration:none;font-weight:bold"">Verificar mi correo</a>
  </p>
  <p>Si el botón no funciona, copia y pega este enlace en tu navegador:</p>
  <p style=""word-break:break-all;color:#6a5f52"">{E(link)}</p>
  <p>El enlace vence en 24 horas. Si no creaste esta cuenta, puedes ignorar este mensaje.</p>
  <p style=""color:#888;font-size:12px"">Hilo y Alma · Figuras tejidas a mano</p>
</div>";
    }
}
