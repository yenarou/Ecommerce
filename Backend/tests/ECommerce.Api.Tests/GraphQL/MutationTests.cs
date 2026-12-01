using ECommerce.Api.GraphQL.Mutations;
using ECommerce.Application.DTOs.Requests;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Factories;
using ECommerce.Application.UseCases.Admin.Categories;
using ECommerce.Application.UseCases.Admin.Orders;
using ECommerce.Application.UseCases.Checkout;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Moq;

namespace ECommerce.Api.Tests.GraphQL;

public class MutationTests
{
    [Fact]
    public async Task AdminCreateCategory_MapsInputAndReturnsCreatedCategory()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.Save(It.IsAny<Category>())).Returns(Task.CompletedTask);
        var mutation = new AdminMutation();

        var response = await mutation.CreateCategory(
            new CreateCategoryInput("decor", "Decor", "Decoration"),
            new CreateCategoryUseCase(repository.Object));

        Assert.Equal("decor", response.Slug);
        Assert.Equal("Decor", response.Name);
        repository.Verify(repo => repo.Save(It.Is<Category>(category =>
            category.Slug == "decor" &&
            category.Name == "Decor")), Times.Once);
    }

    [Fact]
    public async Task AdminUpdateOrderStatus_ReturnsSuccessAfterTransition()
    {
        var order = CreateOrder();
        var repository = new Mock<IOrderRepository>();
        repository.Setup(repo => repo.GetById(order.Id)).ReturnsAsync(order);
        repository.Setup(repo => repo.Save(order)).Returns(Task.CompletedTask);
        var emailSender = new Mock<IOrderEmailSender>();
        emailSender
            .Setup(sender => sender.SendOrderStatusUpdate(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);
        var mutation = new AdminMutation();

        var succeeded = await mutation.UpdateOrderStatus(
            order.Id,
            "Confirmed",
            new UpdateOrderStatusUseCase(repository.Object, emailSender.Object));

        Assert.True(succeeded);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        emailSender.Verify(sender => sender.SendOrderStatusUpdate(order), Times.Once);
    }

    [Fact]
    public async Task CheckoutUpdateCart_ReturnsSuccessAfterSavingUpdatedCart()
    {
        var user = CreateUser();
        var cartRepository = new Mock<ICartRepository>();
        var currentUser = new Mock<ICurrentUser>();
        var cartFactory = new Mock<ICartFactory>();
        currentUser.Setup(service => service.GetUserAsync()).ReturnsAsync(user);
        cartRepository.Setup(repository => repository.GetActiveByUserId(user.Id)).ReturnsAsync((Cart?)null);
        cartFactory.Setup(factory => factory.Create(user, It.IsAny<CartRequest>()))
            .ReturnsAsync(Cart.Create(user));
        cartRepository.Setup(repository => repository.Save(It.IsAny<Cart>())).Returns(Task.CompletedTask);
        var mutation = new CheckoutMutation();

        var succeeded = await mutation.UpdateCart(
            new CartRequest([]),
            new UpdateCartUseCase(currentUser.Object, cartRepository.Object, cartFactory.Object));

        Assert.True(succeeded);
        cartRepository.Verify(repository => repository.Save(It.IsAny<Cart>()), Times.Once);
    }

    private static User CreateUser() =>
        User.CreateLocalUser(
            "Customer",
            Email.Create("customer@example.com"),
            "hash");

    private static Order CreateOrder() =>
        Order.Create(
            CreateUser(),
            Address.Create("Street", "City", "State", "Zip", "Country"));
}
