using ECommerce.Domain.Entities;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Tests;

public class EntityRulesTests
{
    [Fact]
    public void ProductCreate_RejectsInvalidNameAndDescription()
    {
        Assert.Throws<ArgumentException>(() =>
            Product.Create(" ", "Description", Money.Create(1, "MXN"), Quantity.Create(1), CreateCategory(), []));
        Assert.Throws<ArgumentException>(() =>
            Product.Create("Name", new string('x', 1001), Money.Create(1, "MXN"), Quantity.Create(1), CreateCategory(), []));
    }

    [Fact]
    public void ProductUpdates_ChangePublishedStateAndCategory()
    {
        var product = CreateProduct();
        var category = Category.Create("other", "Other");

        product.Unpublish();
        product.UpdateCategory(category);
        product.UpdateName("Updated name");
        product.UpdateDescription("Updated description");
        product.UpdatePrice(Money.Create(20, "MXN"));
        product.Publish();

        Assert.True(product.IsPublished);
        Assert.Equal(category.Id, product.CategoryId);
        Assert.Equal("Updated name", product.Name);
        Assert.Equal("Updated description", product.Description);
        Assert.Equal(Money.Create(20, "MXN"), product.Price);
    }

    [Fact]
    public void ProductRestoreCategory_RejectsMismatchedCategoryId()
    {
        var product = CreateProduct();

        Assert.Throws<ArgumentException>(() => product.RestoreCategory(Category.Create("other", "Other")));
    }

    [Fact]
    public void ProductImages_CanBeAddedAndRemoved()
    {
        var product = CreateProduct();

        product.AddImage("https://example.com/image.jpg", "Product image");
        var image = Assert.Single(product.Images);

        product.RemoveImage(image);

        Assert.Empty(product.Images);
    }

    [Fact]
    public void ImageCreate_RejectsRelativeUrlAndBlankAltText()
    {
        Assert.Throws<ArgumentException>(() => Image.Create("relative/image.jpg", "Alt"));
        Assert.Throws<ArgumentException>(() => Image.Create("https://example.com/image.jpg", " "));
    }

    [Fact]
    public void ImageUpdates_ReplaceUrlAndAltTextAndRejectInvalidValues()
    {
        var image = Image.Create("https://example.com/old.jpg", "Old alt");

        image.UpdateUrl("https://example.com/new.jpg");
        image.UpdateAlt("New alt");

        Assert.Equal("https://example.com/new.jpg", image.Url);
        Assert.Equal("New alt", image.Alt);
        Assert.Throws<ArgumentException>(() => image.UpdateUrl("relative.jpg"));
        Assert.Throws<ArgumentException>(() => image.UpdateAlt(" "));
    }

    [Fact]
    public void CategoryUpdates_ChangeNameDescriptionAndSlug()
    {
        var category = Category.Create("old", "Old");

        category.Update("New", "Updated description");
        category.UpdateSlug("new");

        Assert.Equal("New", category.Name);
        Assert.Equal("Updated description", category.Description);
        Assert.Equal("new", category.Slug);
        Assert.Throws<ArgumentException>(() => category.Update(" ", "Description"));
        Assert.Throws<ArgumentException>(() => category.UpdateSlug(" "));
    }

    [Fact]
    public void CustomizationUpdate_TrimsDescriptionAndUpdatesAdditionalPrice()
    {
        var customization = Customization.Create("Original");

        customization.Update("  Updated  ", 15m);

        Assert.Equal("Updated", customization.Description);
        Assert.Equal(15m, customization.AdditionalPrice);
        Assert.Throws<ArgumentException>(() => customization.Update("Valid", -1m));
    }

    [Fact]
    public void UserCreateLocalUser_SetsLocalProviderAndCustomerRole()
    {
        var user = User.CreateLocalUser("Customer", Email.Create("customer@example.com"), "hash");

        Assert.Equal(AuthProvider.Local, user.AuthProvider);
        Assert.Equal(UserRole.Customer, user.Role);
        Assert.Equal("hash", user.PasswordHash);
        Assert.Null(user.GoogleId);
    }

    [Fact]
    public void UserUpdateProfileAndPassword_ChangeLocalUserValues()
    {
        var user = CreateUser();

        user.UpdateProfile("Updated", Email.Create("updated@example.com"));
        user.UpdatePassword("new-hash");

        Assert.Equal("Updated", user.Name);
        Assert.Equal("updated@example.com", user.Email.Value);
        Assert.Equal("new-hash", user.PasswordHash);
        Assert.Throws<ArgumentException>(() => user.UpdateProfile(" ", user.Email));
        Assert.Throws<ArgumentException>(() => user.UpdatePassword(" "));
    }

    [Fact]
    public void UserUpdatePassword_RejectsGoogleAccount()
    {
        var user = User.CreateGoogleUser("Customer", Email.Create("customer@example.com"), "google-id");

        Assert.Throws<InvalidOperationException>(() => user.UpdatePassword("new-hash"));
    }

    [Fact]
    public void CartConvert_PreventsFurtherMutation()
    {
        var cart = Cart.Create(CreateUser());
        var product = CreateProduct();

        cart.AddCartItem(product, Quantity.Create(1));
        cart.Convert();

        Assert.Equal(CartStatus.Converted, cart.Status);
        Assert.Throws<InvalidOperationException>(() => cart.AddCartItem(product, Quantity.Create(1)));
        Assert.Throws<InvalidOperationException>(() => cart.UpdateTimestamp());
        Assert.Throws<InvalidOperationException>(() => cart.Convert());
    }

    [Fact]
    public void CartItemUpdates_ReplaceQuantityAndCustomization()
    {
        var cart = Cart.Create(CreateUser());
        cart.AddCartItem(CreateProduct(), Quantity.Create(1));
        var item = Assert.Single(cart.Items);
        var customization = Customization.Create("Gift", wrap: true);

        item.UpdateQuantity(Quantity.Create(3));
        item.UpdateCustomization(customization);

        Assert.Equal(3, item.Quantity.Value);
        Assert.Equal(customization.Id, item.CustomizationId);
        Assert.Same(customization, item.Customization);
    }

    [Fact]
    public void OrderAddItemsFromCart_CopiesItemsAndCalculatesTotal()
    {
        var user = CreateUser();
        var product = CreateProduct();
        var cart = Cart.Create(user);
        cart.AddCartItem(product, Quantity.Create(2));
        var order = Order.Create(user, CreateAddress());

        order.AddOrderItems(cart);

        Assert.Single(order.Items);
        Assert.Equal(20m, order.GetTotal().Amount);
        Assert.Equal(user.Id, order.UserId);
    }

    [Fact]
    public void OrderUpdateStatus_RejectsInvalidTransitionAndTerminalOrdersCannotChangeAddress()
    {
        var order = Order.Create(CreateUser(), CreateAddress());

        Assert.Throws<ECommerce.Domain.Exceptions.InvalidOrderStatusTransition>(
            () => order.UpdateStatus(OrderStatus.Shipped));

        order.UpdateStatus(OrderStatus.Cancelled);

        Assert.Throws<InvalidOperationException>(() => order.UpdateAddress(CreateAddress()));
    }

    [Fact]
    public void OrderAddItemsFromCart_RejectsEmptyCart()
    {
        var order = Order.Create(CreateUser(), CreateAddress());
        var emptyCart = Cart.Create(CreateUser());

        Assert.Throws<ArgumentException>(() => order.AddOrderItems(emptyCart));
    }

    private static Product CreateProduct()
    {
        return Product.Create(
            "Product",
            "Description",
            Money.Create(10, "MXN"),
            Quantity.Create(5),
            CreateCategory(),
            []);
    }

    private static Category CreateCategory() => Category.Create("category", "Category");

    private static User CreateUser() =>
        User.CreateLocalUser("Customer", Email.Create("customer@example.com"), "hash");

    private static Address CreateAddress() =>
        Address.Create("Street", "City", "State", "Zip", "Country");
}
