using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Tests;

public class ValueObjectTests
{
    [Fact]
    public void AddressCreate_TrimsAllFields()
    {
        var address = Address.Create(" Street ", " City ", " State ", " Zip ", " Country ");

        Assert.Equal("Street", address.Street);
        Assert.Equal("City", address.City);
        Assert.Equal("State", address.State);
        Assert.Equal("Zip", address.ZipCode);
        Assert.Equal("Country", address.Country);
    }

    [Fact]
    public void AddressCreate_RejectsMissingStreet()
    {
        Assert.Throws<InvalidAddressException>(() =>
            Address.Create(" ", "City", "State", "Zip", "Country"));
    }

    [Fact]
    public void AddressCreate_RejectsMissingCity()
    {
        Assert.Throws<InvalidAddressException>(() =>
            Address.Create("Street", " ", "State", "Zip", "Country"));
    }

    [Fact]
    public void AddressCreate_RejectsMissingState()
    {
        Assert.Throws<InvalidAddressException>(() =>
            Address.Create("Street", "City", " ", "Zip", "Country"));
    }

    [Fact]
    public void AddressCreate_RejectsMissingZipCode()
    {
        Assert.Throws<InvalidAddressException>(() =>
            Address.Create("Street", "City", "State", " ", "Country"));
    }

    [Fact]
    public void AddressCreate_RejectsMissingCountry()
    {
        Assert.Throws<InvalidAddressException>(() =>
            Address.Create("Street", "City", "State", "Zip", " "));
    }

    [Fact]
    public void EmailCreate_NormalizesValue()
    {
        var email = Email.Create("Test@Example.COM");

        Assert.Equal("test@example.com", email.Value);
        Assert.Equal("test@example.com", email.ToString());
    }

    [Fact]
    public void EmailCreate_RejectsInvalidAddress()
    {
        Assert.Throws<InvalidEmailException>(() => Email.Create("not-an-email"));
    }

    [Theory]
    [InlineData("GODE561231GR8")]
    [InlineData("ABC010101AB1")]
    [InlineData("XAXX010101000")]
    [InlineData("XEXX010101000")]
    public void RfcIsValid_AcceptsValidRfcs(string value)
    {
        Assert.True(Rfc.IsValid(value));
        Assert.Equal(value, Rfc.Create(value).Value);
    }

    [Fact]
    public void RfcCreate_NormalizesValue()
    {
        var rfc = Rfc.Create(" gode561231gr8 ");

        Assert.Equal("GODE561231GR8", rfc.Value);
        Assert.Equal("GODE561231GR8", rfc.ToString());
    }

    [Theory]
    [InlineData("GODE561231GR9")]
    [InlineData("GODE561331GR8")]
    [InlineData("ABC010101AB2")]
    [InlineData("INVALID")]
    [InlineData("XAXX01010100")]
    public void RfcIsValid_RejectsInvalidRfcs(string value)
    {
        Assert.False(Rfc.IsValid(value));
        Assert.Throws<InvalidRfcException>(() => Rfc.Create(value));
    }

    [Fact]
    public void MoneyCreate_NormalizesCurrencyAndSupportsArithmetic()
    {
        var money = Money.Create(12.50m, "mxn");

        Assert.Equal("MXN", money.Currency);
        Assert.Equal(Money.Create(15m, "MXN"), money.Add(2.50m));
        Assert.Equal(Money.Create(7.50m, "MXN"), money.Subtract(Money.Create(5m, "MXN")));
    }

    [Fact]
    public void MoneyCreate_RejectsNegativeAmount()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Money.Create(-1m, "MXN"));
    }

    [Fact]
    public void MoneyArithmetic_RejectsDifferentCurrencies()
    {
        var mxn = Money.Create(10m, "MXN");
        var usd = Money.Create(1m, "USD");

        Assert.Throws<DifferentCurrenciesException>(() => mxn.Add(usd));
        Assert.Throws<DifferentCurrenciesException>(() => mxn.Subtract(usd));
    }

    [Fact]
    public void MoneySubtract_RejectsInsufficientAmount()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Money.Create(5m, "MXN").Subtract(Money.Create(6m, "MXN")));
    }

    [Fact]
    public void QuantityCreate_AllowsZeroAndIncreaseDecreaseReturnNewValues()
    {
        var quantity = Quantity.Create(3);

        Assert.Equal(0, Quantity.Create(0).Value);
        Assert.Equal(5, quantity.Increase(2).Value);
        Assert.Equal(1, quantity.Decrease(2).Value);
        Assert.Equal(3, quantity.Value);
    }

    [Fact]
    public void QuantityCreate_RejectsNegativeValue()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Quantity.Create(-1));
    }

    [Fact]
    public void QuantityDecrease_RejectsAmountGreaterThanAvailable()
    {
        Assert.Throws<InsufficientQuantityException>(() => Quantity.Create(2).Decrease(3));
    }

    [Theory]
    [InlineData("Pending", "Confirmed")]
    [InlineData("Pending", "Cancelled")]
    [InlineData("Confirmed", "Shipped")]
    [InlineData("Confirmed", "Cancelled")]
    [InlineData("Shipped", "Delivered")]
    public void OrderStatusTransitionTo_AllowsConfiguredTransitions(string current, string next)
    {
        var result = OrderStatus.FromString(current).TransitionTo(OrderStatus.FromString(next));

        Assert.Equal(next, result.Value);
    }

    [Theory]
    [InlineData("Pending", "Shipped")]
    [InlineData("Shipped", "Cancelled")]
    [InlineData("Delivered", "Cancelled")]
    [InlineData("Cancelled", "Pending")]
    public void OrderStatusTransitionTo_RejectsUnconfiguredTransitions(string current, string next)
    {
        Assert.Throws<InvalidOrderStatusTransition>(() =>
            OrderStatus.FromString(current).TransitionTo(OrderStatus.FromString(next)));
    }

    [Fact]
    public void OrderStatusFromString_RejectsUnknownValue()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => OrderStatus.FromString("unknown"));
    }
}
