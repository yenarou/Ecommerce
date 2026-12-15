using ECommerce.Application.DTOs;
using ECommerce.Application.DTOs.Requests;
using ECommerce.Application.Interfaces;
using ECommerce.Application.UseCases.Checkout;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Moq;

namespace ECommerce.Application.Tests.UseCases.Checkout;

public class RequestCfdiUseCaseTests
{
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly Mock<IOrderRepository> _orders = new();
    private readonly Mock<ICfdiAdapter> _adapter = new();

    [Fact]
    public async Task Execute_WhenOrderIsPaid_RequestsSimulationWithOrderSnapshotAndStableKey()
    {
        var (user, order) = CreateOrder(OrderStatus.Confirmed);
        _currentUser.Setup(service => service.GetUserAsync()).ReturnsAsync(user);
        _orders.Setup(repository => repository.GetById(order.Id)).ReturnsAsync(order);

        CfdiIssueRequest? sentRequest = null;
        _adapter.Setup(adapter => adapter.IssueAsync(It.IsAny<CfdiIssueRequest>(), It.IsAny<CancellationToken>()))
            .Callback<CfdiIssueRequest, CancellationToken>((request, _) => sentRequest = request)
            .ReturnsAsync(new CfdiIssueResult("Simulation", "SimulationOnly", true, "SIM-123", null, null, 100, 16, 116, null, null, "Demo only"));

        var result = await CreateUseCase().Execute(CreateRequest(order.Id));

        Assert.NotNull(sentRequest);
        Assert.Equal(order.Id.ToString("N"), sentRequest!.IdempotencyKey);
        Assert.Equal(order.Id, sentRequest.OrderId);
        Assert.Equal("G03", sentRequest.CfdiUse);
        Assert.Equal("PUE", sentRequest.PaymentMethod);
        Assert.Equal(order.Total.Amount, sentRequest.Total);
        Assert.Equal(order.Total.Amount, sentRequest.Concepts.Sum(concept => concept.Amount));
        Assert.True(result.IsSimulation);
        Assert.Null(result.Uuid);
    }

    [Fact]
    public async Task Execute_WhenOrderIsPending_RejectsInvoiceWithoutCallingAdapter()
    {
        var (user, order) = CreateOrder(OrderStatus.Pending);
        _currentUser.Setup(service => service.GetUserAsync()).ReturnsAsync(user);
        _orders.Setup(repository => repository.GetById(order.Id)).ReturnsAsync(order);

        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateUseCase().Execute(CreateRequest(order.Id)));

        _adapter.Verify(adapter => adapter.IssueAsync(It.IsAny<CfdiIssueRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("INVALID")]
    [InlineData("GODE561231GR9")]
    public async Task Execute_WhenRfcIsInvalid_RejectsRequestBeforeCallingAdapter(string rfc)
    {
        var request = CreateRequest(Guid.NewGuid()) with { Rfc = rfc };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateUseCase().Execute(request));

        _currentUser.Verify(service => service.GetUserAsync(), Times.Never);
        _adapter.Verify(adapter => adapter.IssueAsync(It.IsAny<CfdiIssueRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Execute_WhenOrderBelongsToAnotherUser_RejectsRequest()
    {
        var (_, order) = CreateOrder(OrderStatus.Confirmed);
        var anotherUser = User.CreateLocalUser("Another customer", Email.Create("another@example.com"), "hash");
        _currentUser.Setup(service => service.GetUserAsync()).ReturnsAsync(anotherUser);
        _orders.Setup(repository => repository.GetById(order.Id)).ReturnsAsync(order);

        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateUseCase().Execute(CreateRequest(order.Id)));

        Assert.NotEqual(anotherUser.Id, order.User.Id);
        _adapter.Verify(adapter => adapter.IssueAsync(It.IsAny<CfdiIssueRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private RequestCfdiUseCase CreateUseCase() => new(_currentUser.Object, _orders.Object, _adapter.Object);

    private static RequestCfdiRequest CreateRequest(Guid orderId) => new(
        orderId,
        "XAXX010101000",
        "Cliente de prueba",
        "616",
        "44100",
        "G03",
        "03",
        "cliente@example.com");

    private static (User User, Order Order) CreateOrder(OrderStatus status)
    {
        var user = User.CreateLocalUser("Customer", Email.Create("customer@example.com"), "hash");
        var product = Product.Create(
            "Producto tejido",
            "Descripción",
            Money.Create(116, "MXN"),
            Quantity.Create(5),
            Category.Create("tejidos", "Tejidos"),
            []);
        var cart = Cart.Create(user);
        cart.AddCartItem(product, Quantity.Create(1));
        var order = Order.Create(user, Address.Create("Calle 1", "Guadalajara", "Jalisco", "44100", "México"));
        order.AddOrderItems(cart);
        if (status != OrderStatus.Pending)
            order.UpdateStatus(status);

        return (user, order);
    }
}
