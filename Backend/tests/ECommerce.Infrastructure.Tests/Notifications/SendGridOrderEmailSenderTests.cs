using System.Net;
using System.Text.Json;
using ECommerce.Domain.Entities;
using ECommerce.Domain.ValueObjects;
using ECommerce.Infrastructure.Notifications;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Tests.Notifications;

public class SendGridOrderEmailSenderTests
{
    [Fact]
    public async Task SendOrderStatusUpdate_IncludesTheNewStatusInSubjectAndBody()
    {
        var handler = new RecordingHttpMessageHandler();
        var sender = new SendGridOrderEmailSender(
            new HttpClient(handler),
            Options.Create(new SendGridOptions
            {
                ApiKey = "test-api-key",
                FromEmail = "shop@example.com"
            }),
            NullLogger<SendGridOrderEmailSender>.Instance);
        var user = User.CreateLocalUser("Customer", Email.Create("customer@example.com"), "hash");
        var order = Order.Create(
            user,
            Address.Create("Street", "City", "State", "Zip", "Country"));
        order.UpdateStatus(OrderStatus.Confirmed);
        order.UpdateStatus(OrderStatus.Shipped);

        await sender.SendOrderStatusUpdate(order);

        Assert.Equal("https://api.sendgrid.com/v3/mail/send", handler.RequestUri?.ToString());
        Assert.Equal("Bearer", handler.AuthorizationScheme);
        Assert.NotNull(handler.RequestBody);
        using var payload = JsonDocument.Parse(handler.RequestBody!);
        Assert.Contains("enviado", payload.RootElement.GetProperty("subject").GetString());
        Assert.Contains(
            "enviado",
            payload.RootElement.GetProperty("content")[0].GetProperty("value").GetString());
    }

    private sealed class RecordingHttpMessageHandler : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }
        public string? AuthorizationScheme { get; private set; }
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            AuthorizationScheme = request.Headers.Authorization?.Scheme;
            RequestBody = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.Accepted);
        }
    }
}
