using ECommerce.Application.DTOs.Requests.Admin;
using ECommerce.Application.Services;
using ECommerce.Application.UseCases.Admin.Products;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Models;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Services;
using ECommerce.Domain.ValueObjects;
using Moq;

namespace ECommerce.Application.Tests.UseCases.Admin;

public class AdminProductUseCaseTests
{
    [Fact]
    public async Task CreateProduct_SavesProductAndLogsInitialStock()
    {
        var productRepository = new Mock<IProductRepository>();
        var categoryRepository = new Mock<ICategoryRepository>();
        var movements = new Mock<IStockMovementRepository>();
        var category = CreateCategory();
        Product? savedProduct = null;
        categoryRepository.Setup(repo => repo.GetById(category.Id)).ReturnsAsync(category);
        productRepository.Setup(repo => repo.Save(It.IsAny<Product>()))
            .Callback<Product>(product => savedProduct = product)
            .Returns(Task.CompletedTask);
        movements.Setup(repo => repo.Add(It.IsAny<StockMovement>())).Returns(Task.CompletedTask);
        var useCase = new CreateProductUseCase(
            productRepository.Object,
            categoryRepository.Object,
            new InventoryService(productRepository.Object, movements.Object));

        var response = await useCase.Execute(new CreateProductRequest(
            "Product",
            "Description",
            12,
            "MXN",
            4,
            category.Id,
            ["https://example.com/product.jpg"]));

        Assert.NotNull(savedProduct);
        Assert.Equal(4, savedProduct!.Stock.Value);
        Assert.Equal(category.Id, response.CategoryId);
        Assert.Single(response.Images);
        movements.Verify(repo => repo.Add(It.Is<StockMovement>(movement =>
            movement.Quantity == 4 &&
            movement.Reason == StockMovementReason.Initial)), Times.Once);
    }

    [Fact]
    public async Task CreateProduct_WhenCategoryIsMissingDoesNotSave()
    {
        var productRepository = new Mock<IProductRepository>();
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(repo => repo.GetById(It.IsAny<Guid>())).ReturnsAsync((Category?)null);
        var useCase = new CreateProductUseCase(
            productRepository.Object,
            categoryRepository.Object,
            new InventoryService(
                productRepository.Object,
                Mock.Of<IStockMovementRepository>()));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            useCase.Execute(new CreateProductRequest(
                "Product",
                "Description",
                12,
                "MXN",
                0,
                Guid.NewGuid(),
                null)));

        productRepository.Verify(repo => repo.Save(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task UpdateProduct_UpdatesFieldsAndLogsStockDelta()
    {
        var productRepository = new Mock<IProductRepository>();
        var categoryRepository = new Mock<ICategoryRepository>();
        var movements = new Mock<IStockMovementRepository>();
        var product = CreateProduct(stock: 2);
        var category = CreateCategory();
        productRepository.Setup(repo => repo.GetById(product.Id)).ReturnsAsync(product);
        categoryRepository.Setup(repo => repo.GetById(category.Id)).ReturnsAsync(category);
        productRepository.Setup(repo => repo.Save(product)).Returns(Task.CompletedTask);
        movements.Setup(repo => repo.Add(It.IsAny<StockMovement>())).Returns(Task.CompletedTask);
        var useCase = new UpdateProductUseCase(
            productRepository.Object,
            categoryRepository.Object,
            new InventoryService(productRepository.Object, movements.Object));

        var response = await useCase.Execute(
            product.Id,
            "Updated product",
            "Updated description",
            18,
            "MXN",
            5,
            category.Id);

        Assert.Equal("Updated product", response.Name);
        Assert.Equal(5, response.Stock);
        Assert.Equal(category.Id, product.CategoryId);
        movements.Verify(repo => repo.Add(It.Is<StockMovement>(movement =>
            movement.Quantity == 3 &&
            movement.Reason == StockMovementReason.Adjustment)), Times.Once);
    }

    [Fact]
    public async Task UpdateProductPrice_UpdatesAndSavesPrice()
    {
        var product = CreateProduct(stock: 2);
        var repository = new Mock<IProductRepository>();
        repository.Setup(repo => repo.GetById(product.Id)).ReturnsAsync(product);
        repository.Setup(repo => repo.Save(product)).Returns(Task.CompletedTask);
        var useCase = new UpdateProductPriceUseCase(repository.Object);

        var response = await useCase.Execute(product.Id, 25, "MXN");

        Assert.Equal(25m, response.Price);
        repository.Verify(repo => repo.Save(product), Times.Once);
    }

    [Fact]
    public async Task SetProductPublication_UpdatesAndSavesProduct()
    {
        var product = CreateProduct(stock: 1);
        var repository = new Mock<IProductRepository>();
        repository.Setup(repo => repo.GetById(product.Id)).ReturnsAsync(product);
        repository.Setup(repo => repo.Save(product)).Returns(Task.CompletedTask);
        var useCase = new SetProductPublicationUseCase(repository.Object);

        var unpublished = await useCase.Execute(product.Id, false);

        Assert.False(product.IsPublished);
        Assert.Equal(product.Id, unpublished.Id);
        var published = await useCase.Execute(product.Id, true);

        Assert.True(product.IsPublished);
        Assert.Equal(product.Id, published.Id);
        repository.Verify(repo => repo.Save(product), Times.Exactly(2));
    }

    [Fact]
    public async Task DeleteProduct_DeletesFoundProductAndRejectsMissingProduct()
    {
        var product = CreateProduct(stock: 1);
        var repository = new Mock<IProductRepository>();
        repository.Setup(repo => repo.GetById(product.Id)).ReturnsAsync(product);
        repository.Setup(repo => repo.Delete(product.Id)).Returns(Task.CompletedTask);
        repository.Setup(repo => repo.GetById(It.Is<Guid>(id => id != product.Id)))
            .ReturnsAsync((Product?)null);
        var useCase = new DeleteProductUseCase(repository.Object);

        await useCase.Execute(product.Id);
        await Assert.ThrowsAsync<ECommerce.Domain.Exceptions.ProductNotFoundException>(() =>
            useCase.Execute(Guid.NewGuid()));

        repository.Verify(repo => repo.Delete(product.Id), Times.Once);
    }

    [Fact]
    public async Task GetAdminProducts_MapsRepositoryProducts()
    {
        var product = CreateProduct(stock: 1);
        var repository = new Mock<IProductRepository>();
        repository.Setup(repo => repo.GetAll()).ReturnsAsync([product]);
        var useCase = new GetAdminProductsUseCase(repository.Object);

        var response = await useCase.Execute();

        Assert.Equal(product.Id, Assert.Single(response).Id);
    }

    [Fact]
    public async Task UpdateProductImage_ReplacesImagesAndAttemptsToDeletePreviousOnes()
    {
        var product = CreateProduct(stock: 1);
        product.AddImage("https://example.com/old.jpg", "Old image");
        var oldImageUrl = Assert.Single(product.Images).Url;
        var repository = new Mock<IProductRepository>();
        var imageStorage = new Mock<IImageStorage>();
        repository.Setup(repo => repo.GetById(product.Id)).ReturnsAsync(product);
        repository.Setup(repo => repo.Save(product)).Returns(Task.CompletedTask);
        imageStorage.Setup(storage => storage.DeleteAsync(oldImageUrl)).Returns(Task.CompletedTask);
        var useCase = new UpdateProductImageUseCase(repository.Object, imageStorage.Object);

        var response = await useCase.Execute(product.Id, "https://example.com/new.jpg");

        Assert.Equal("https://example.com/new.jpg", Assert.Single(product.Images).Url);
        Assert.Single(response.Images);
        imageStorage.Verify(storage => storage.DeleteAsync(oldImageUrl), Times.Once);
    }

    [Fact]
    public async Task UpdateProductImage_SuppressesOldImageDeletionFailureAfterSaving()
    {
        var product = CreateProduct(stock: 1);
        product.AddImage("https://example.com/old.jpg", "Old image");
        var oldImageUrl = Assert.Single(product.Images).Url;
        var repository = new Mock<IProductRepository>();
        var imageStorage = new Mock<IImageStorage>();
        repository.Setup(repo => repo.GetById(product.Id)).ReturnsAsync(product);
        repository.Setup(repo => repo.Save(product)).Returns(Task.CompletedTask);
        imageStorage.Setup(storage => storage.DeleteAsync(oldImageUrl))
            .ThrowsAsync(new IOException("storage unavailable"));
        var useCase = new UpdateProductImageUseCase(repository.Object, imageStorage.Object);

        var response = await useCase.Execute(product.Id, "https://example.com/new.jpg");

        Assert.Single(response.Images);
        repository.Verify(repo => repo.Save(product), Times.Once);
    }

    private static Category CreateCategory() => Category.Create("category", "Category");

    private static Product CreateProduct(int stock) =>
        Product.Create(
            "Product",
            "Description",
            Money.Create(10, "MXN"),
            Quantity.Create(stock),
            CreateCategory(),
            []);
}
