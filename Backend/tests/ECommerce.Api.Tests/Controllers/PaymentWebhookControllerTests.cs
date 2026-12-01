using System.Text.Json;
using ECommerce.Api.Controllers;
using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Application.UseCases.Checkout;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ECommerce.Api.Tests.Controllers;

public class PaymentWebhookControllerTests
{
    [Fact]
    public async Task Webhook_WhenBodyHasNoPaymentIdReturnsOkWithoutGatewayCall()
    {
        var gateway = new Mock<IPaymentGateway>();
        var controller = CreateController(gateway.Object, new Mock<IOrderRepository>().Object,
            new Mock<IProductRepository>().Object);

        var result = await controller.Webhook(ParseJson("""{"data":{}}"""));

        Assert.IsType<OkResult>(result);
        gateway.Verify(service => service.GetPaymentAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Webhook_WhenGatewayPaymentIsProcessedConfirmsOrder()
    {
        var (order, product) = CreateOrderWithProduct();
        var orderRepository = new Mock<IOrderRepository>();
        var productRepository = new Mock<IProductRepository>();
        var gateway = new Mock<IPaymentGateway>();
        orderRepository.Setup(repository => repository.GetById(order.Id)).ReturnsAsync(order);
        orderRepository.Setup(repository => repository.Save(order)).Returns(Task.CompletedTask);
        productRepository.Setup(repository => repository.GetById(product.Id)).ReturnsAsync(product);
        productRepository.Setup(repository => repository.Save(product)).Returns(Task.CompletedTask);
        gateway.Setup(service => service.GetPaymentAsync("gateway-order"))
            .ReturnsAsync(new PaymentResult(
                "gateway-order",
                order.Id,
                "processed",
                "approved",
                null,
                null));
        var controller = CreateController(gateway.Object, orderRepository.Object, productRepository.Object);

        var result = await controller.Webhook(
            ParseJson("""{"data":{"id":"gateway-order"}}"""));

        Assert.IsType<OkResult>(result);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(3, product.Stock.Value);
        gateway.Verify(service => service.GetPaymentAsync("gateway-order"), Times.Once);
    }

    [Fact]
    public async Task Webhook_WhenGatewayPaymentIsNotProcessedDoesNotConfirmOrder()
    {
        var gateway = new Mock<IPaymentGateway>();
        gateway.Setup(service => service.GetPaymentAsync("gateway-order"))
            .ReturnsAsync(new PaymentResult(
                "gateway-order",
                Guid.NewGuid(),
                "pending",
                "in_process",
                null,
                null));
        var orderRepository = new Mock<IOrderRepository>();
        var controller = CreateController(
            gateway.Object,
            orderRepository.Object,
            new Mock<IProductRepository>().Object);

        var result = await controller.Webhook(
            ParseJson("""{"data":{"id":"gateway-order"}}"""));

        Assert.IsType<OkResult>(result);
        orderRepository.Verify(repository => repository.GetById(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Webhook_WhenGatewayThrowsStillReturnsOk()
    {
        var gateway = new Mock<IPaymentGateway>();
        gateway.Setup(service => service.GetPaymentAsync("gateway-order"))
            .ThrowsAsync(new InvalidOperationException("gateway unavailable"));
        var controller = CreateController(
            gateway.Object,
            new Mock<IOrderRepository>().Object,
            new Mock<IProductRepository>().Object);

        var result = await controller.Webhook(
            ParseJson("""{"data":{"id":"gateway-order"}}"""));

        Assert.IsType<OkResult>(result);
    }

    private static PaymentWebhookController CreateController(
        IPaymentGateway gateway,
        IOrderRepository orderRepository,
        IProductRepository productRepository)
    {
        var emailSender = new Mock<IOrderEmailSender>();
        emailSender
            .Setup(sender => sender.SendOrderConfirmation(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);
        var confirmation = new ConfirmOrderPaymentUseCase(
            orderRepository,
            productRepository,
            emailSender.Object);
        return new PaymentWebhookController(
            gateway,
            confirmation,
            Mock.Of<ILogger<PaymentWebhookController>>());
    }

    private static JsonElement ParseJson(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static (Order Order, Product Product) CreateOrderWithProduct()
    {
        var user = User.CreateLocalUser(
            "Customer",
            Email.Create("customer@example.com"),
            "hash");
        var product = Product.Create(
            "Product",
            "Description",
            Money.Create(10, "MXN"),
            Quantity.Create(5),
            Category.Create("category", "Category"),
            []);
        var cart = Cart.Create(user);
        cart.AddCartItem(product, Quantity.Create(2));
        var order = Order.Create(
            user,
            Address.Create("Street", "City", "State", "Zip", "Country"));
        order.AddOrderItems(cart);
        return (order, product);
    }
}
