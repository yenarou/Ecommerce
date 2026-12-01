using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Notifications;

public class SendGridOrderEmailSender(
    HttpClient http,
    IOptions<SendGridOptions> options,
    ILogger<SendGridOrderEmailSender> logger) : IOrderEmailSender
{
    private readonly SendGridOptions _options = options.Value;

    public async Task SendOrderStatusUpdate(Order order)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey) || string.IsNullOrWhiteSpace(_options.FromEmail))
        {
            logger.LogInformation("SendGrid sin configurar: no se envía la actualización del pedido {OrderId}.", order.Id);
            return;
        }

        try
        {
            var statusLabel = GetStatusLabel(order.Status.Value);
            var body = new
            {
                personalizations = new[]
                {
                    new { to = new[] { new { email = order.User.Email.Value, name = order.User.Name } } }
                },
                from = new { email = _options.FromEmail, name = _options.FromName },
                subject = $"Actualización de tu pedido #{order.Id.ToString()[..8].ToUpperInvariant()}: {statusLabel}",
                content = new[] { new { type = "text/html", value = BuildHtml(order, statusLabel) } }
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
            logger.LogWarning(ex, "No se pudo enviar la actualización del pedido {OrderId}.", order.Id);
        }
    }

    private static string GetStatusLabel(string status) => status switch
    {
        "Pending" => "pendiente",
        "Confirmed" => "pago confirmado",
        "Shipped" => "enviado",
        "Delivered" => "entregado",
        "Cancelled" => "cancelado",
        _ => status
    };

    private static string BuildHtml(Order order, string statusLabel)
    {
        static string E(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);
        static string Fmt(decimal v) => "$" + v.ToString("0.00", CultureInfo.InvariantCulture);

        var rows = new StringBuilder();
        foreach (var item in order.Items)
        {
            var unit = item.UnitPrice.Amount + (item.Customization?.AdditionalPrice ?? 0);
            var subtotal = unit * item.Quantity.Value;
            rows.Append("<tr>")
                .Append($"<td style=\"padding:8px;border-bottom:1px solid #eee\">{E(item.ProductName)}</td>")
                .Append($"<td style=\"padding:8px;border-bottom:1px solid #eee;text-align:center\">{item.Quantity.Value}</td>")
                .Append($"<td style=\"padding:8px;border-bottom:1px solid #eee;text-align:right\">{Fmt(subtotal)}</td>")
                .Append("</tr>");
        }

        var a = order.Address;
        return $@"
<div style=""font-family:Arial,sans-serif;max-width:560px;margin:auto;color:#2b2420"">
  <h1 style=""color:#8a2f3a"">Actualización de tu pedido</h1>
  <p>Hola {E(order.User.Name)}, el estado de tu pedido <strong>#{order.Id.ToString()[..8].ToUpperInvariant()}</strong> cambió a <strong>{E(statusLabel)}</strong>.</p>
  <p>Pronto nos pondremos en contacto para coordinar el tejido y la entrega.</p>
  <table style=""width:100%;border-collapse:collapse"">
    <thead><tr>
      <th style=""text-align:left;padding:8px;border-bottom:2px solid #8a2f3a"">Producto</th>
      <th style=""padding:8px;border-bottom:2px solid #8a2f3a"">Cant.</th>
      <th style=""text-align:right;padding:8px;border-bottom:2px solid #8a2f3a"">Importe</th>
    </tr></thead>
    <tbody>{rows}</tbody>
  </table>
  <p style=""text-align:right;font-size:18px""><strong>Total: {Fmt(order.Total.Amount)} {E(order.Total.Currency)}</strong></p>
  <h3>Dirección de entrega</h3>
  <p>{E(a.Street)}<br/>{E(a.City)}, {E(a.State)} {E(a.ZipCode)}<br/>{E(a.Country)}</p>
  <p style=""color:#888;font-size:12px"">Hilo y Alma · Figuras tejidas a mano</p>
</div>";
    }
}