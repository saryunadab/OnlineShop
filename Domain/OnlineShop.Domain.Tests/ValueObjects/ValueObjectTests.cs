using OnlineShop.ValueObjects;
using OnlineShop.ValueObjects.Exceptions;

namespace OnlineShop.Domain.Tests.ValueObjects;

public class ValueObjectTests
{
    // ---------- ProductName ----------

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ProductName_EmptyOrWhitespace_Throws(string? value)
    {
        Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new ProductName(value!));
    }

    [Fact]
    public void ProductName_MaxLength_IsAllowed()
    {
        Assert.Equal(200, new ProductName(new string('а', 200)).Value.Length);
    }

    [Fact]
    public void ProductName_AboveMaxLength_Throws()
    {
        var ex = Assert.Throws<ArgumentLongValueException>(() => new ProductName(new string('а', 201)));

        Assert.Equal(200, ex.MaxLength);
    }

    // ---------- Quantity ----------

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(1000)]
    public void Quantity_ValidValues_KeepValue(int value)
    {
        Assert.Equal(value, new Quantity(value).Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1001)]
    [InlineData(int.MaxValue)]
    public void Quantity_OutOfRange_Throws(int value)
    {
        Assert.Throws<ArgumentOutOfRangeValueException>(() => new Quantity(value));
    }

    // ---------- Money ----------

    [Theory]
    [InlineData(0.01)]
    [InlineData(99.99)]
    [InlineData(1500)]
    [InlineData(1000000000)]
    public void Money_ValidAmounts_KeepValue(double amount)
    {
        Assert.Equal((decimal)amount, new Money((decimal)amount).Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void Money_ZeroOrNegative_Throws(double amount)
    {
        Assert.Throws<InvalidMoneyAmountException>(() => new Money((decimal)amount));
    }

    [Fact]
    public void Money_MoreThanTwoDecimalPlaces_Throws()
    {
        Assert.Throws<InvalidMoneyAmountException>(() => new Money(10.123m));
    }

    [Fact]
    public void Money_AboveMaximum_Throws()
    {
        Assert.Throws<InvalidMoneyAmountException>(() => new Money(1_000_000_000.01m));
    }

    [Fact]
    public void Money_TwoDecimalPlaces_IsAllowed()
    {
        Assert.Equal(10.50m, new Money(10.50m).Value);
    }

    // ---------- Currency ----------

    [Theory]
    [InlineData("RUB")]
    [InlineData("USD")]
    [InlineData("EUR")]
    public void Currency_Supported_KeepsCode(string code)
    {
        Assert.Equal(code, new Currency(code).Value);
    }

    [Theory]
    [InlineData("GBP")]
    [InlineData("rub")]
    [InlineData("RUBLE")]
    [InlineData("12")]
    public void Currency_Unsupported_Throws(string code)
    {
        var ex = Assert.Throws<UnsupportedCurrencyException>(() => new Currency(code));

        Assert.Contains(code, ex.Message);
        Assert.Contains("RUB", ex.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Currency_EmptyOrWhitespace_Throws(string? code)
    {
        Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new Currency(code!));
    }

    [Fact]
    public void Currency_StaticShortcuts_HaveExpectedCodes()
    {
        Assert.Equal("RUB", Currency.Rub.Value);
        Assert.Equal("USD", Currency.Usd.Value);
        Assert.Equal("EUR", Currency.Eur.Value);
    }

    // ---------- равенство ----------

    [Fact]
    public void Equals_SameTypeSameValue_ReturnsTrue()
    {
        var first = new Currency("RUB");
        var second = Currency.Rub;

        Assert.True(first.Equals(second));
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equals_SameTypeDifferentValue_ReturnsFalse()
    {
        Assert.True(Currency.Rub != Currency.Usd);
        Assert.False(Currency.Rub.Equals(Currency.Usd));
    }

    [Fact]
    public void Equals_Money_SameAmountIsEqual()
    {
        Assert.True(new Money(10m).Equals(new Money(10.00m)));
    }

    [Fact]
    public void Equals_DifferentTypesWithSameNumber_ReturnsFalse()
    {
        Assert.False(new Quantity(5).Equals(new Quantity(6)));
        Assert.False(new ProductName("abc").Equals(new Currency("RUB")));
    }

    [Fact]
    public void ToString_ReturnsValueAsText()
    {
        Assert.Equal("RUB", Currency.Rub.ToString());
        Assert.Equal("5", new Quantity(5).ToString());
    }
}
