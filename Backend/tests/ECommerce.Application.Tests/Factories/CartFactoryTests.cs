using ECommerce.Application.DTOs.Requests;
using ECommerce.Application.Factories;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Moq;

namespace ECommerce.Application.Tests.Factories;

public class CartFactoryTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly CartFactory _factory;

    public CartFactoryTests()
    {
        _factory = new CartFactory(_productRepository.Object);
    }

    [Fact]
    public async Task Create_MapsRequestedItemsAndCustomization()
    {
        var user = CreateUser();
        var product = CreateProduct();
        _productRepository.Setup(repository => repository.GetById(product.Id)).ReturnsAsync(product);
        var request = new CartRequest(
        [
            new CartItemRequest(
                product.Id,
                new CustomizationRequest("Personalize colors", true),
                2)
        ]);

        var cart = await _factory.Create(user, request);

        var item = Assert.Single(cart.Items);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(2, item.Quantity.Value);
        Assert.NotNull(item.Customization);
        Assert.Equal("Personalize colors", item.Customization!.Description);
        Assert.True(item.Customization.IsWrap);
    }

    [Fact]
    public async Task Create_LeavesCustomizationNullWhenNoOptionsWereRequested()
    {
        var user = CreateUser();
        var product = CreateProduct();
        _productRepository.Setup(repository => repository.GetById(product.Id)).ReturnsAsync(product);
        var request = new CartRequest(
        [
            new CartItemRequest(product.Id, new CustomizationRequest(" ", false), 1)
        ]);

        var cart = await _factory.Create(user, request);

        Assert.Null(Assert.Single(cart.Items).Customization);
    }

    [Fact]
    public async Task Create_RejectsMissingProduct()
    {
        var user = CreateUser();
        var productId = Guid.NewGuid();
        _productRepository.Setup(repository => repository.GetById(productId)).ReturnsAsync((Product?)null);
        var request = new CartRequest([new CartItemRequest(productId, null, 1)]);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _factory.Create(user, request));
    }

    [Fact]
    public async Task Create_RejectsNegativeQuantity()
    {
        var user = CreateUser();
        var product = CreateProduct();
        _productRepository.Setup(repository => repository.GetById(product.Id)).ReturnsAsync(product);
        var request = new CartRequest([new CartItemRequest(product.Id, null, -1)]);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _factory.Create(user, request));
    }

    private static User CreateUser() =>
        User.CreateLocalUser("Customer", Email.Create("customer@example.com"), "hash");

    private static Product CreateProduct() =>
        Product.Create(
            "Product",
            "Description",
            Money.Create(10, "MXN"),
            Quantity.Create(5),
            Category.Create("category", "Category"),
            []);
}
