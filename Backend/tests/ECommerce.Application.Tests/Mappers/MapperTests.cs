using ECommerce.Application.Mappers;
using ECommerce.Domain.Entities;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.Tests.Mappers;

public class MapperTests
{
    [Fact]
    public void ProductMapper_MapsCategoryPriceStockAndImages()
    {
        var product = CreateProduct();
        product.AddImage("https://example.com/product.jpg", "Product image");

        var response = ProductMapper.ToResponse(product);

        Assert.Equal(product.Id, response.Id);
        Assert.Equal(product.Category.Id, response.CategoryId);
        Assert.Equal(product.Category.Name, response.CategoryName);
        Assert.Equal(product.Price.Amount, response.Price);
        Assert.Equal(product.Stock.Value, response.Stock);
        Assert.Equal("https://example.com/product.jpg", Assert.Single(response.Images).Url);
    }

    [Fact]
    public void AddressCategoryAndCustomizationMappers_CopyDomainValues()
    {
        var address = Address.Create("Street", "City", "State", "Zip", "Country");
        var category = Category.Create("decor", "Decor", "Description");
        var customization = Customization.Create("Personalize colors", wrap: true);

        var addressResponse = address.ToResponse();
        var categoryResponse = CategoryMapper.ToResponse(category);
        var customizationResponse = customization.ToResponse();

        Assert.Equal("Street", addressResponse.Street);
        Assert.Equal(category.Id, categoryResponse.Id);
        Assert.Equal("decor", categoryResponse.Slug);
        Assert.Equal("Personalize colors", customizationResponse.Description);
        Assert.True(customizationResponse.IsWrap);
    }

    [Fact]
    public void CartMapper_MapsItemsProductAndCustomization()
    {
        var user = CreateUser();
        var cart = Cart.Create(user);
        var product = CreateProduct();
        var customization = Customization.Create("Gift", wrap: true);
        cart.AddCartItem(product, Quantity.Create(2), customization);

        var response = CartMapper.CartToResponse(cart);

        var item = Assert.Single(response.Items);
        Assert.Equal(cart.Id, response.Id);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(product.Id, item.Product.Id);
        Assert.NotNull(item.Customization);
        Assert.True(item.Customization!.IsWrap);
    }

    [Fact]
    public void OrderMapper_MapsAddressItemsAndOrderProductSnapshot()
    {
        var user = CreateUser();
        var cart = Cart.Create(user);
        var product = CreateProduct();
        cart.AddCartItem(product, Quantity.Create(3));
        var order = Order.Create(
            user,
            Address.Create("Street", "City", "State", "Zip", "Country"));
        order.AddOrderItems(cart);

        var response = OrderMapper.ToResponse(order);

        var item = Assert.Single(response.Items);
        Assert.Equal(order.Id, response.Id);
        Assert.Equal("Street", response.Address.Street);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(product.Name, item.Product.Name);
        Assert.Equal(3, item.Quantity);
        Assert.Equal(product.Price.Amount, item.Product.Price);
        Assert.Equal(product.Price.Currency, item.Product.Currency);
    }

    [Fact]
    public void OrderProductMapper_MapsProductSummary()
    {
        var product = CreateProduct();

        var response = product.ToResponse();

        Assert.Equal(product.Id, response.Id);
        Assert.Equal(product.Name, response.Name);
        Assert.Equal(product.Price.Amount, response.Price);
        Assert.Equal(product.Price.Currency, response.Currency);
    }

    private static Product CreateProduct() =>
        Product.Create(
            "Product",
            "Description",
            Money.Create(10, "MXN"),
            Quantity.Create(5),
            Category.Create("category", "Category"),
            []);

    private static User CreateUser() =>
        User.CreateLocalUser("Customer", Email.Create("customer@example.com"), "hash");
}
