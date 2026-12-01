using ECommerce.Application.DTOs;
using ECommerce.Application.DTOs.Requests;
using ECommerce.Application.Interfaces;
using ECommerce.Application.UseCases.Checkout;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Moq;

namespace ECommerce.Application.Tests.UseCases.Checkout;

public class PayOrderUseCaseTests
{
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IOrderEmailSender> _emailSender = new();
    private readonly Mock<IPaymentGateway> _paymentGateway = new();
    private readonly ConfirmOrderPaymentUseCase _confirmOrderPayment;

    public PayOrderUseCaseTests()
    {
        _emailSender
            .Setup(sender => sender.SendOrderConfirmation(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);
        _confirmOrderPayment = new ConfirmOrderPaymentUseCase(
            _orderRepository.Object,
            _productRepository.Object,
            _emailSender.Object);
    }

    [Fact]
    public async Task Execute_WhenOrderBelongsToCurrentUserAndPaymentProcesses_ConfirmsOrder()
    {
        var (user, order, product) = CreateOrder(stock: 5, quantity: 2);
        _currentUser.Setup(service => service.GetUserAsync()).ReturnsAsync(user);
        _orderRepository.Setup(repository => repository.GetById(order.Id)).ReturnsAsync(order);
        _orderRepository.Setup(repository => repository.Save(order)).Returns(Task.CompletedTask);
        _productRepository.Setup(repository => repository.GetById(product.Id)).ReturnsAsync(product);
        _productRepository.Setup(repository => repository.Save(product)).Returns(Task.CompletedTask);
        PaymentRequest? sentRequest = null;
        _paymentGateway
            .Setup(gateway => gateway.CreatePaymentAsync(It.IsAny<PaymentRequest>()))
            .Callback<PaymentRequest>(request => sentRequest = request)
            .ReturnsAsync(new PaymentResult("gateway-id", order.Id, "processed", "approved", null, null));

        var response = await CreateUseCase().Execute(CreateRequest(order.Id));

        Assert.True(response.Paid);
        Assert.Equal("processed", response.Status);
        Assert.NotNull(sentRequest);
        Assert.Equal(order.Id, sentRequest!.OrderId);
        Assert.Equal(20m, sentRequest.Amount);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(3, product.Stock.Value);
    }

    [Fact]
    public async Task Execute_WhenPaymentIsNotProcessed_ReturnsPendingResultWithoutConfirming()
    {
        var (user, order, product) = CreateOrder(stock: 5, quantity: 2);
        _currentUser.Setup(service => service.GetUserAsync()).ReturnsAsync(user);
        _orderRepository.Setup(repository => repository.GetById(order.Id)).ReturnsAsync(order);
        _paymentGateway
            .Setup(gateway => gateway.CreatePaymentAsync(It.IsAny<PaymentRequest>()))
            .ReturnsAsync(new PaymentResult("gateway-id", order.Id, "pending", "in_process", "ticket", "reference"));

        var response = await CreateUseCase().Execute(CreateRequest(order.Id));

        Assert.False(response.Paid);
        Assert.Equal("pending", response.Status);
        Assert.Equal("ticket", response.TicketUrl);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(5, product.Stock.Value);
        _productRepository.Verify(repository => repository.GetById(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Execute_WhenOrderIsMissingOrOwnedByAnotherUser_ThrowsNotFound()
    {
        var user = CreateUser("customer@example.com");
        _currentUser.Setup(service => service.GetUserAsync()).ReturnsAsync(user);

        var missingOrderId = Guid.NewGuid();
        _orderRepository.Setup(repository => repository.GetById(missingOrderId)).ReturnsAsync((Order?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            CreateUseCase().Execute(CreateRequest(missingOrderId)));

        var (otherUser, otherOrder, _) = CreateOrder(stock: 1, quantity: 1);
        _orderRepository.Setup(repository => repository.GetById(otherOrder.Id)).ReturnsAsync(otherOrder);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            CreateUseCase().Execute(CreateRequest(otherOrder.Id)));

        Assert.NotEqual(user.Id, otherUser.Id);
        _paymentGateway.Verify(gateway => gateway.CreatePaymentAsync(It.IsAny<PaymentRequest>()), Times.Never);
    }

    [Fact]
    public async Task Execute_WhenOrderIsNotPending_RejectsPayment()
    {
        var (user, order, _) = CreateOrder(stock: 1, quantity: 1);
        order.UpdateStatus(OrderStatus.Confirmed);
        _currentUser.Setup(service => service.GetUserAsync()).ReturnsAsync(user);
        _orderRepository.Setup(repository => repository.GetById(order.Id)).ReturnsAsync(order);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            CreateUseCase().Execute(CreateRequest(order.Id)));

        _paymentGateway.Verify(gateway => gateway.CreatePaymentAsync(It.IsAny<PaymentRequest>()), Times.Never);
    }

    private PayOrderUseCase CreateUseCase() =>
        new(
            _currentUser.Object,
            _orderRepository.Object,
            _paymentGateway.Object,
            _confirmOrderPayment);

    private static PayOrderRequest CreateRequest(Guid orderId) =>
        new(
            orderId,
            "card",
            new PayerDto("customer@example.com", "Customer", "Example", null, null),
            new CardDto("token", "visa", "credit_card", 1));

    private static (User User, Order Order, Product Product) CreateOrder(int stock, int quantity)
    {
        var user = CreateUser("customer@example.com");
        var product = Product.Create(
            "Product",
            "Description",
            Money.Create(10, "MXN"),
            Quantity.Create(stock),
            Category.Create("category", "Category"),
            []);
        var cart = Cart.Create(user);
        cart.AddCartItem(product, Quantity.Create(quantity));
        var order = Order.Create(
            user,
            Address.Create("Street", "City", "State", "Zip", "Country"));
        order.AddOrderItems(cart);

        return (user, order, product);
    }

    private static User CreateUser(string email) =>
        User.CreateLocalUser("Customer", Email.Create(email), "hash");
}
