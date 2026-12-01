using ECommerce.Application.Services;
using ECommerce.Application.UseCases.Admin.Inventory;
using ECommerce.Application.UseCases.Admin.Products;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Models;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Moq;

namespace ECommerce.Application.Tests.UseCases.Admin;

public class AdminInventoryUseCaseTests
{
    [Fact]
    public async Task UpdateProductStock_WhenTargetDiffersAppliesAdjustment()
    {
        var product = CreateProduct(stock: 3);
        var products = new Mock<IProductRepository>();
        var movements = new Mock<IStockMovementRepository>();
        products.Setup(repo => repo.GetById(product.Id)).ReturnsAsync(product);
        products.Setup(repo => repo.Save(product)).Returns(Task.CompletedTask);
        movements.Setup(repo => repo.Add(It.IsAny<StockMovement>())).Returns(Task.CompletedTask);
        var inventory = new InventoryService(products.Object, movements.Object);
        var useCase = new UpdateProductStockUseCase(products.Object, inventory);

        var response = await useCase.Execute(product.Id, 7, "admin@example.com");

        Assert.Equal(7, response.Stock);
        movements.Verify(repo => repo.Add(It.Is<StockMovement>(movement =>
            movement.Quantity == 4 &&
            movement.CreatedBy == "admin@example.com")), Times.Once);
    }

    [Fact]
    public async Task UpdateProductStock_WhenTargetIsUnchangedDoesNotWrite()
    {
        var product = CreateProduct(stock: 3);
        var products = new Mock<IProductRepository>();
        var movements = new Mock<IStockMovementRepository>();
        products.Setup(repo => repo.GetById(product.Id)).ReturnsAsync(product);
        var useCase = new UpdateProductStockUseCase(
            products.Object,
            new InventoryService(products.Object, movements.Object));

        var response = await useCase.Execute(product.Id, 3);

        Assert.Equal(3, response.Stock);
        movements.Verify(repo => repo.Add(It.IsAny<StockMovement>()), Times.Never);
        products.Verify(repo => repo.Save(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task UpdateProductStock_RejectsNegativeTargetBeforeRepositoryLookup()
    {
        var products = new Mock<IProductRepository>();
        var useCase = new UpdateProductStockUseCase(
            products.Object,
            new InventoryService(products.Object, Mock.Of<IStockMovementRepository>()));

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            useCase.Execute(Guid.NewGuid(), -1));

        products.Verify(repo => repo.GetById(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task AdjustProductStock_AppliesMovementAndReturnsUpdatedProduct()
    {
        var product = CreateProduct(stock: 3);
        var products = new Mock<IProductRepository>();
        var movements = new Mock<IStockMovementRepository>();
        products.Setup(repo => repo.GetById(product.Id)).ReturnsAsync(product);
        products.Setup(repo => repo.Save(product)).Returns(Task.CompletedTask);
        movements.Setup(repo => repo.Add(It.IsAny<StockMovement>())).Returns(Task.CompletedTask);
        var useCase = new AdjustProductStockUseCase(
            new InventoryService(products.Object, movements.Object));

        var response = await useCase.Execute(product.Id, -1, "operator");

        Assert.Equal(2, response.Stock);
        movements.Verify(repo => repo.Add(It.Is<StockMovement>(movement =>
            movement.Quantity == -1 &&
            movement.Reason == StockMovementReason.Adjustment)), Times.Once);
    }

    [Fact]
    public async Task GetStockMovements_ClampsTakeToSupportedRangeAndMapsResults()
    {
        var productId = Guid.NewGuid();
        var movement = StockMovement.Create(
            productId,
            "Product",
            2,
            StockMovementReason.Purchase);
        var repository = new Mock<IStockMovementRepository>();
        repository.Setup(repo => repo.GetRecent(productId, 500)).ReturnsAsync([movement]);
        var useCase = new GetStockMovementsUseCase(repository.Object);

        var response = await useCase.Execute(productId, 900);

        var item = Assert.Single(response);
        Assert.Equal(movement.Id, item.Id);
        Assert.Equal(2, item.Quantity);
        repository.Verify(repo => repo.GetRecent(productId, 500), Times.Once);
    }

    private static Product CreateProduct(int stock) =>
        Product.Create(
            "Product",
            "Description",
            Money.Create(10, "MXN"),
            Quantity.Create(stock),
            Category.Create("category", "Category"),
            []);
}
