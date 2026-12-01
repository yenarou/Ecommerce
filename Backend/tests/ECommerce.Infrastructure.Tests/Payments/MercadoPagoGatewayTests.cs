using System.Net;
using System.Text;
using System.Text.Json;
using ECommerce.Application.DTOs;
using ECommerce.Infrastructure.Payments;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Tests.Payments;

public class MercadoPagoGatewayTests
{
    [Fact]
    public async Task CreatePaymentAsync_CardBuildsRequestAndMapsResponse()
    {
        var orderId = Guid.NewGuid();
        var handler = new StubHttpMessageHandler(_ => JsonResponse(
            HttpStatusCode.OK,
            $$"""
              {
                "id": "gateway-order",
                "external_reference": "{{orderId}}",
                "status": "processed",
                "status_detail": "accredited",
                "transactions": {
                  "payments": [
                    { "payment_method": { "ticket_url": "https://example.com/ticket", "reference": "ref-123" } }
                  ]
                }
              }
              """));
        var gateway = CreateGateway(handler);

        var result = await gateway.CreatePaymentAsync(CreateRequest(
            orderId,
            "card",
            new CardDto("card-token", "visa", "credit_card", 3)));

        Assert.Equal("gateway-order", result.GatewayOrderId);
        Assert.Equal(orderId, result.OrderId);
        Assert.Equal("processed", result.Status);
        Assert.Equal("https://example.com/ticket", result.TicketUrl);
        Assert.Equal("ref-123", result.Reference);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal("Bearer unit-test-access-token", handler.Authorization);
        Assert.False(string.IsNullOrWhiteSpace(handler.IdempotencyKey));

        using var requestBody = JsonDocument.Parse(handler.RequestBody!);
        var root = requestBody.RootElement;
        Assert.Equal("1234.50", root.GetProperty("total_amount").GetString());
        Assert.Equal(orderId.ToString(), root.GetProperty("external_reference").GetString());
        var paymentMethod = root.GetProperty("transactions")
            .GetProperty("payments")[0]
            .GetProperty("payment_method");
        Assert.Equal("card-token", paymentMethod.GetProperty("token").GetString());
        Assert.Equal(3, paymentMethod.GetProperty("installments").GetInt32());
        Assert.False(root.TryGetProperty("expiration_time", out _));
    }

    [Fact]
    public async Task CreatePaymentAsync_BankTransferIncludesExpiration()
    {
        var handler = new StubHttpMessageHandler(_ => JsonResponse(
            HttpStatusCode.OK,
            """{"id":"gateway-order","status":"pending"}"""));
        var gateway = CreateGateway(handler);

        await gateway.CreatePaymentAsync(CreateRequest(Guid.NewGuid(), "spei", null));

        using var requestBody = JsonDocument.Parse(handler.RequestBody!);
        var root = requestBody.RootElement;
        Assert.Equal("P3D", root.GetProperty("expiration_time").GetString());
        var paymentMethod = root.GetProperty("transactions")
            .GetProperty("payments")[0]
            .GetProperty("payment_method");
        Assert.Equal("clabe", paymentMethod.GetProperty("id").GetString());
        Assert.Equal("bank_transfer", paymentMethod.GetProperty("type").GetString());
    }

    [Fact]
    public async Task CreatePaymentAsync_WhenCardDataIsMissing_RejectsBeforeSendingRequest()
    {
        var handler = new StubHttpMessageHandler(_ =>
            JsonResponse(HttpStatusCode.OK, """{"id":"unused"}"""));
        var gateway = CreateGateway(handler);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            gateway.CreatePaymentAsync(CreateRequest(Guid.NewGuid(), "card", null)));

        Assert.Null(handler.Method);
    }

    [Fact]
    public async Task CreatePaymentAsync_WhenGatewayReturnsPaymentRejection_MapsFailedResult()
    {
        var orderId = Guid.NewGuid();
        var handler = new StubHttpMessageHandler(_ => JsonResponse(
            HttpStatusCode.PaymentRequired,
            $$"""{"id":"gateway-order","external_reference":"{{orderId}}","status_detail":"cc_rejected"}"""));
        var gateway = CreateGateway(handler);

        var result = await gateway.CreatePaymentAsync(CreateRequest(
            orderId,
            "card",
            new CardDto("token", "visa", "credit_card", 1)));

        Assert.Equal("failed", result.Status);
        Assert.Equal("cc_rejected", result.StatusDetail);
        Assert.Equal(orderId, result.OrderId);
    }

    [Fact]
    public async Task CreatePaymentAsync_WhenGatewayReturnsUnexpectedError_Throws()
    {
        var handler = new StubHttpMessageHandler(_ => JsonResponse(
            HttpStatusCode.InternalServerError,
            """{"message":"service unavailable"}"""));
        var gateway = CreateGateway(handler);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            gateway.CreatePaymentAsync(CreateRequest(
                Guid.NewGuid(),
                "card",
                new CardDto("token", "visa", "credit_card", 1))));

        Assert.Contains("500", exception.Message);
        Assert.Contains("service unavailable", exception.Message);
    }

    [Fact]
    public async Task GetPaymentAsync_UsesOrderEndpointAndMapsResult()
    {
        var handler = new StubHttpMessageHandler(_ => JsonResponse(
            HttpStatusCode.OK,
            """{"id":"gateway-order","status":"pending"}"""));
        var gateway = CreateGateway(handler);

        var result = await gateway.GetPaymentAsync("gateway-order");

        Assert.Equal("gateway-order", result.GatewayOrderId);
        Assert.Equal(HttpMethod.Get, handler.Method);
        Assert.EndsWith("/v1/orders/gateway-order", handler.RequestUri!.AbsolutePath);
    }

    private static MercadoPagoGateway CreateGateway(StubHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler);
        var options = Options.Create(new MercadoPagoOptions
        {
            AccessToken = "unit-test-access-token"
        });
        return new MercadoPagoGateway(httpClient, options);
    }

    private static PaymentRequest CreateRequest(Guid orderId, string option, CardDto? card) =>
        new(
            orderId,
            1234.5m,
            option,
            new PayerDto("person@example.com", "First", "Last", "ID", "123"),
            card);

    private static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, string json) =>
        new(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        public HttpMethod? Method { get; private set; }
        public Uri? RequestUri { get; private set; }
        public string? Authorization { get; private set; }
        public string? IdempotencyKey { get; private set; }
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Method = request.Method;
            RequestUri = request.RequestUri;
            Authorization = request.Headers.Authorization?.ToString();
            IdempotencyKey = request.Headers.TryGetValues("X-Idempotency-Key", out var values)
                ? values.Single()
                : null;
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);

            return responseFactory(request);
        }
    }
}
