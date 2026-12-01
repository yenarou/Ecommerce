using ECommerce.Application.Interfaces;
using ECommerce.Application.UseCases.Admin.Categories;
using ECommerce.Application.UseCases.Admin.Orders;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Moq;

namespace ECommerce.Application.Tests.UseCases.Admin;

public class AdminCategoryAndOrderUseCaseTests
{
    [Fact]
    public async Task CreateCategory_CreatesAndSavesCategory()
    {
        var repository = new Mock<ICategoryRepository>();
        Category? savedCategory = null;
        repository.Setup(repo => repo.Save(It.IsAny<Category>()))
            .Callback<Category>(category => savedCategory = category)
            .Returns(Task.CompletedTask);
        var useCase = new CreateCategoryUseCase(repository.Object);

        var result = await useCase.Execute("decor", "Decor", "Decoration");

        Assert.NotNull(savedCategory);
        Assert.Equal("decor", result.Slug);
        Assert.Equal("Decor", savedCategory!.Name);
        repository.Verify(repo => repo.Save(result), Times.Once);
    }

    [Fact]
    public async Task UpdateCategory_ChangesAndSavesFoundCategory()
    {
        var category = Category.Create("decor", "Old name");
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.GetById(category.Id)).ReturnsAsync(category);
        repository.Setup(repo => repo.Save(category)).Returns(Task.CompletedTask);
        var useCase = new UpdateCategoryUseCase(repository.Object);

        var result = await useCase.Execute(category.Id, "New name", "Updated description");

        Assert.Same(category, result);
        Assert.Equal("New name", category.Name);
        Assert.Equal("Updated description", category.Description);
        repository.Verify(repo => repo.Save(category), Times.Once);
    }

    [Fact]
    public async Task UpdateAndDeleteCategory_WhenCategoryIsMissingThrowWithoutSaving()
    {
        var repository = new Mock<ICategoryRepository>();
        var categoryId = Guid.NewGuid();
        repository.Setup(repo => repo.GetById(categoryId)).ReturnsAsync((Category?)null);
        var update = new UpdateCategoryUseCase(repository.Object);
        var delete = new DeleteCategoryUseCase(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            update.Execute(categoryId, "Name", "Description"));
        await Assert.ThrowsAsync<ArgumentException>(() => delete.Execute(categoryId));

        repository.Verify(repo => repo.Save(It.IsAny<Category>()), Times.Never);
        repository.Verify(repo => repo.Delete(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task DeleteCategory_DeletesFoundCategory()
    {
        var category = Category.Create("decor", "Decor");
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.GetById(category.Id)).ReturnsAsync(category);
        repository.Setup(repo => repo.Delete(category.Id)).Returns(Task.CompletedTask);
        var useCase = new DeleteCategoryUseCase(repository.Object);

        await useCase.Execute(category.Id);

        repository.Verify(repo => repo.Delete(category.Id), Times.Once);
    }

    [Theory]
    [InlineData("Pending", "Confirmed")]
    [InlineData("Pending", "Cancelled")]
    [InlineData("Confirmed", "Shipped")]
    [InlineData("Confirmed", "Cancelled")]
    [InlineData("Shipped", "Delivered")]
    public async Task UpdateOrderStatus_TransitionsSavesAndNotifies(string currentStatus, string nextStatus)
    {
        var order = CreateOrder();
        if (currentStatus == "Confirmed")
            order.UpdateStatus(OrderStatus.Confirmed);
        else if (currentStatus == "Shipped")
        {
            order.UpdateStatus(OrderStatus.Confirmed);
            order.UpdateStatus(OrderStatus.Shipped);
        }

        var repository = new Mock<IOrderRepository>();
        repository.Setup(repo => repo.GetById(order.Id)).ReturnsAsync(order);
        repository.Setup(repo => repo.Save(order)).Returns(Task.CompletedTask);
        var emailSender = new Mock<IOrderEmailSender>();
        emailSender
            .Setup(sender => sender.SendOrderStatusUpdate(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);
        var useCase = new UpdateOrderStatusUseCase(repository.Object, emailSender.Object);

        await useCase.Execute(order.Id, nextStatus);

        Assert.Equal(OrderStatus.FromString(nextStatus), order.Status);
        repository.Verify(repo => repo.Save(order), Times.Once);
        emailSender.Verify(
            sender => sender.SendOrderStatusUpdate(It.Is<Order>(updated => updated.Status == OrderStatus.FromString(nextStatus))),
            Times.Once);
    }

    [Fact]
    public async Task UpdateOrderStatus_RejectsMissingOrderAndInvalidTransition()
    {
        var repository = new Mock<IOrderRepository>();
        var missingId = Guid.NewGuid();
        repository.Setup(repo => repo.GetById(missingId)).ReturnsAsync((Order?)null);
        var useCase = new UpdateOrderStatusUseCase(repository.Object, Mock.Of<IOrderEmailSender>());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            useCase.Execute(missingId, "Confirmed"));

        var order = CreateOrder();
        repository.Setup(repo => repo.GetById(order.Id)).ReturnsAsync(order);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            useCase.Execute(order.Id, "not-a-status"));
        await Assert.ThrowsAsync<ECommerce.Domain.Exceptions.InvalidOrderStatusTransition>(() =>
            useCase.Execute(order.Id, "Shipped"));

        repository.Verify(repo => repo.Save(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task GetAdminOrders_MapsOrdersAndSingleOrder()
    {
        var order = CreateOrder();
        var product = Product.Create(
            "Figura",
            "Figura personalizada",
            Money.Create(100m, "MXN"),
            Quantity.Create(5),
            Category.Create("figuras", "Figuras"),
            []);
        var cart = Cart.Create(order.User);
        cart.AddCartItem(product, Quantity.Create(2), Customization.Create("Colores azul y oro", wrap: true, additionalPrice: 25m));
        order.AddOrderItems(cart);
        var repository = new Mock<IOrderRepository>();
        repository.Setup(repo => repo.GetAll()).ReturnsAsync([order]);
        repository.Setup(repo => repo.GetById(order.Id)).ReturnsAsync(order);
        var getAll = new GetAdminOrdersUseCase(repository.Object);
        var getOne = new GetAdminOrderUseCase(repository.Object);

        var all = await getAll.Execute();
        var one = await getOne.Execute(order.Id);

        Assert.Equal(order.Id, Assert.Single(all).Id);
        Assert.NotNull(one);
        Assert.Equal(order.User.Name, one.CustomerName);
        Assert.Equal(order.User.Email.Value, one.CustomerEmail);
        Assert.Equal(250m, one.Total);
        var item = Assert.Single(one.Items);
        Assert.Equal("Figura", item.Name);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(100m, item.UnitPrice);
        Assert.NotNull(item.Customization);
        Assert.Equal("Colores azul y oro", item.Customization.Description);
        Assert.True(item.Customization.IsWrap);
        Assert.Equal(25m, item.Customization.AdditionalPrice);
    }

    [Fact]
    public async Task GetAdminOrder_WhenMissingReturnsNull()
    {
        var repository = new Mock<IOrderRepository>();
        repository.Setup(repo => repo.GetById(It.IsAny<Guid>())).ReturnsAsync((Order?)null);
        var useCase = new GetAdminOrderUseCase(repository.Object);

        var result = await useCase.Execute(Guid.NewGuid());

        Assert.Null(result);
    }

    private static Order CreateOrder()
    {
        var user = User.CreateLocalUser(
            "Customer",
            Email.Create("customer@example.com"),
            "hash");
        return Order.Create(
            user,
            Address.Create("Street", "City", "State", "Zip", "Country"));
    }
}
