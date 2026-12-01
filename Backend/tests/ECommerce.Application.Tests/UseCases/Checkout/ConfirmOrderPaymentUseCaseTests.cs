using ECommerce.Application.Interfaces;
using ECommerce.Application.UseCases.Checkout;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Moq;

namespace ECommerce.Application.Tests.UseCases.Checkout;

public class ConfirmOrderPaymentUseCaseTests
{
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IOrderEmailSender> _emailSender = new();
    private readonly ConfirmOrderPaymentUseCase _useCase;

    public ConfirmOrderPaymentUseCaseTests()
    {
        _emailSender
            .Setup(sender => sender.SendOrderStatusUpdate(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);
        _useCase = new ConfirmOrderPaymentUseCase(
            _orderRepository.Object,
            _productRepository.Object,
            _emailSender.Object);
    }

    [Fact]
    public async Task Execute_WhenOrderIsPending_DecreasesStockAndConfirmsOrder()
    {
        var (order, product) = CreateOrderWithProduct(stock: 5, orderedQuantity: 2);
        _orderRepository.Setup(repository => repository.GetById(order.Id)).ReturnsAsync(order);
        _productRepository.Setup(repository => repository.GetById(product.Id)).ReturnsAsync(product);
        _productRepository.Setup(repository => repository.Save(product)).Returns(Task.CompletedTask);
        _orderRepository.Setup(repository => repository.Save(order)).Returns(Task.CompletedTask);

        await _useCase.Execute(order.Id);

        Assert.Equal(3, product.Stock.Value);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        _productRepository.Verify(repository => repository.Save(product), Times.Once);
        _orderRepository.Verify(repository => repository.Save(order), Times.Once);
        _emailSender.Verify(
            sender => sender.SendOrderStatusUpdate(It.Is<Order>(updated => updated.Status == OrderStatus.Confirmed)),
            Times.Once);
    }

    [Fact]
    public async Task Execute_WhenOrderDoesNotExist_Throws()
    {
        var orderId = Guid.NewGuid();
        _orderRepository.Setup(repository => repository.GetById(orderId)).ReturnsAsync((Order?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(orderId));

        _productRepository.Verify(repository => repository.GetById(It.IsAny<Guid>()), Times.Never);
        _orderRepository.Verify(repository => repository.Save(It.IsAny<Order>()), Times.Never);
        _emailSender.Verify(sender => sender.SendOrderStatusUpdate(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task Execute_WhenOrderIsNotPending_DoesNotProcessPaymentTwice()
    {
        var (order, product) = CreateOrderWithProduct(stock: 5, orderedQuantity: 2);
        order.UpdateStatus(OrderStatus.Confirmed);
        _orderRepository.Setup(repository => repository.GetById(order.Id)).ReturnsAsync(order);

        await _useCase.Execute(order.Id);

        Assert.Equal(5, product.Stock.Value);
        _productRepository.Verify(repository => repository.GetById(It.IsAny<Guid>()), Times.Never);
        _orderRepository.Verify(repository => repository.Save(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task Execute_WhenProductDoesNotExist_ThrowsWithoutSavingOrder()
    {
        var (order, product) = CreateOrderWithProduct(stock: 5, orderedQuantity: 2);
        _orderRepository.Setup(repository => repository.GetById(order.Id)).ReturnsAsync(order);
        _productRepository.Setup(repository => repository.GetById(product.Id)).ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(order.Id));

        _orderRepository.Verify(repository => repository.Save(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task Execute_WhenStockIsInsufficient_ThrowsWithoutConfirmingOrder()
    {
        var (order, product) = CreateOrderWithProduct(stock: 1, orderedQuantity: 2);
        _orderRepository.Setup(repository => repository.GetById(order.Id)).ReturnsAsync(order);
        _productRepository.Setup(repository => repository.GetById(product.Id)).ReturnsAsync(product);

        await Assert.ThrowsAsync<InsufficientQuantityException>(() => _useCase.Execute(order.Id));

        Assert.Equal(OrderStatus.Pending, order.Status);
        _productRepository.Verify(repository => repository.Save(It.IsAny<Product>()), Times.Never);
        _orderRepository.Verify(repository => repository.Save(It.IsAny<Order>()), Times.Never);
    }

    private static (Order Order, Product Product) CreateOrderWithProduct(int stock, int orderedQuantity)
    {
        var user = User.CreateLocalUser("Customer", Email.Create("customer@example.com"), "hash");
        var product = Product.Create(
            "Product",
            "Description",
            Money.Create(10, "MXN"),
            Quantity.Create(stock),
            Category.Create("category", "Category"),
            []);
        var cart = Cart.Create(user);
        cart.AddCartItem(product, Quantity.Create(orderedQuantity));
        var order = Order.Create(
            user,
            Address.Create("Street", "City", "State", "Zip", "Country"));
        order.AddOrderItems(cart);

        return (order, product);
    }
}
