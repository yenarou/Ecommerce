using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Models;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Moq;

namespace ECommerce.Application.Tests.Services;

public class InventoryServiceTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IStockMovementRepository> _movementRepository = new();
    private readonly InventoryService _service;

    public InventoryServiceTests()
    {
        _service = new InventoryService(_productRepository.Object, _movementRepository.Object);
    }

    [Fact]
    public async Task Apply_UpdatesStockAndRecordsMovement()
    {
        var product = CreateProduct(stock: 5);
        StockMovement? recordedMovement = null;
        _productRepository.Setup(repository => repository.GetById(product.Id)).ReturnsAsync(product);
        _movementRepository
            .Setup(repository => repository.Add(It.IsAny<StockMovement>()))
            .Callback<StockMovement>(movement => recordedMovement = movement)
            .Returns(Task.CompletedTask);
        _productRepository
            .Setup(repository => repository.Save(product))
            .Returns(Task.CompletedTask);

        var result = await _service.Apply(
            product.Id,
            3,
            StockMovementReason.Adjustment,
            createdBy: "admin");

        Assert.Same(product, result);
        Assert.Equal(8, product.Stock.Value);
        Assert.NotNull(recordedMovement);
        Assert.Equal(3, recordedMovement!.Quantity);
        Assert.Equal(StockMovementReason.Adjustment, recordedMovement.Reason);
        Assert.Equal("admin", recordedMovement.CreatedBy);
        _movementRepository.Verify(repository => repository.Add(It.IsAny<StockMovement>()), Times.Once);
        _productRepository.Verify(repository => repository.Save(product), Times.Once);
    }

    [Fact]
    public async Task Apply_RejectsZeroDeltaWithoutAccessingRepositories()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.Apply(Guid.NewGuid(), 0, StockMovementReason.Adjustment));

        _productRepository.Verify(repository => repository.GetById(It.IsAny<Guid>()), Times.Never);
        _movementRepository.Verify(repository => repository.Add(It.IsAny<StockMovement>()), Times.Never);
    }

    [Fact]
    public async Task Apply_RejectsMissingProduct()
    {
        var productId = Guid.NewGuid();
        _productRepository.Setup(repository => repository.GetById(productId)).ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<ProductNotFoundException>(() =>
            _service.Apply(productId, 1, StockMovementReason.Adjustment));

        _movementRepository.Verify(repository => repository.Add(It.IsAny<StockMovement>()), Times.Never);
    }

    [Fact]
    public async Task Apply_RejectsStockBelowZeroWithoutRecordingMovement()
    {
        var product = CreateProduct(stock: 2);
        _productRepository.Setup(repository => repository.GetById(product.Id)).ReturnsAsync(product);

        await Assert.ThrowsAsync<InsufficientQuantityException>(() =>
            _service.Apply(product.Id, -3, StockMovementReason.Adjustment));

        Assert.Equal(2, product.Stock.Value);
        _movementRepository.Verify(repository => repository.Add(It.IsAny<StockMovement>()), Times.Never);
        _productRepository.Verify(repository => repository.Save(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task Log_DoesNotRecordZeroDelta()
    {
        var product = CreateProduct(stock: 1);

        await _service.Log(product, 0, StockMovementReason.Adjustment);

        _movementRepository.Verify(repository => repository.Add(It.IsAny<StockMovement>()), Times.Never);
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
