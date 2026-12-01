using ECommerce.Application.UseCases.Catalog;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace ECommerce.Application.Tests.UseCases.Catalog;

public class GetProductDetailsUseCaseTests
{
    [Fact]
    public async Task Execute_ShouldReturnNull_WhenProductDoesNotExist()
    {
        var productRepository = new Mock<IProductRepository>();
        var productId = Guid.NewGuid();
        productRepository
            .Setup(repository => repository.GetById(productId))
            .ReturnsAsync((Product?)null);

        var useCase = new GetProductDetailsUseCase(productRepository.Object);

        var result = await useCase.Execute(productId);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Execute_ShouldMapProduct_WhenProductExists()
    {
        var category = Category.Create("decor", "Decor");
        var product = Product.Create(
            "Product",
            "Description",
            Money.Create(12, "MXN"),
            Quantity.Create(3),
            category,
            []);
        var productRepository = new Mock<IProductRepository>();
        productRepository
            .Setup(repository => repository.GetById(product.Id))
            .ReturnsAsync(product);
        var useCase = new GetProductDetailsUseCase(productRepository.Object);

        var response = await useCase.Execute(product.Id);

        response.Should().NotBeNull();
        response!.Id.Should().Be(product.Id);
        response.CategoryName.Should().Be(category.Name);
        response.Price.Should().Be(12);
    }
}
