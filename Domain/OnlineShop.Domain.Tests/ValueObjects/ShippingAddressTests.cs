using OnlineShop.ValueObjects;
using OnlineShop.ValueObjects.Exceptions;

namespace OnlineShop.Domain.Tests.ValueObjects;

public class ShippingAddressTests
{
    [Fact]
    public void Constructor_ValidData_SetsAllFields()
    {
        var address = new ShippingAddress("ул. Ленина, д. 1", "Новосибирск", "630000", "Россия");

        Assert.Equal("ул. Ленина, д. 1", address.Street);
        Assert.Equal("Новосибирск", address.City);
        Assert.Equal("630000", address.ZipCode);
        Assert.Equal("Россия", address.Country);
    }

    [Fact]
    public void Constructor_TrimsSurroundingWhitespace()
    {
        var address = new ShippingAddress("  ул. Ленина  ", " Омск ", " 644000 ", " Россия ");

        Assert.Equal("ул. Ленина", address.Street);
        Assert.Equal("Омск", address.City);
        Assert.Equal("644000", address.ZipCode);
        Assert.Equal("Россия", address.Country);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyStreet_Throws(string? street)
    {
        Assert.Throws<ArgumentNullOrWhiteSpaceException>(
            () => new ShippingAddress(street!, "Город", "123456", "Страна"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyCity_Throws(string? city)
    {
        Assert.Throws<ArgumentNullOrWhiteSpaceException>(
            () => new ShippingAddress("Улица", city!, "123456", "Страна"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyZipCode_Throws(string? zipCode)
    {
        Assert.Throws<ArgumentNullOrWhiteSpaceException>(
            () => new ShippingAddress("Улица", "Город", zipCode!, "Страна"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyCountry_Throws(string? country)
    {
        Assert.Throws<ArgumentNullOrWhiteSpaceException>(
            () => new ShippingAddress("Улица", "Город", "123456", country!));
    }

    [Fact]
    public void Constructor_StreetAboveMax_Throws()
    {
        Assert.Throws<ArgumentLongValueException>(
            () => new ShippingAddress(new string('а', 201), "Город", "123456", "Страна"));
    }

    [Fact]
    public void Constructor_CityAboveMax_Throws()
    {
        Assert.Throws<ArgumentLongValueException>(
            () => new ShippingAddress("Улица", new string('а', 101), "123456", "Страна"));
    }

    [Fact]
    public void Constructor_ZipCodeAboveMax_Throws()
    {
        Assert.Throws<ArgumentLongValueException>(
            () => new ShippingAddress("Улица", "Город", new string('1', 21), "Страна"));
    }

    [Fact]
    public void Constructor_CountryAboveMax_Throws()
    {
        Assert.Throws<ArgumentLongValueException>(
            () => new ShippingAddress("Улица", "Город", "123456", new string('а', 101)));
    }

    [Fact]
    public void Constructor_MaxLengths_AreAllowed()
    {
        var address = new ShippingAddress(
            new string('а', ShippingAddress.MaxStreetLength),
            new string('б', ShippingAddress.MaxCityLength),
            new string('1', ShippingAddress.MaxZipCodeLength),
            new string('в', ShippingAddress.MaxCountryLength));

        Assert.Equal(200, address.Street.Length);
        Assert.Equal(100, address.City.Length);
        Assert.Equal(20, address.ZipCode.Length);
        Assert.Equal(100, address.Country.Length);
    }

    [Fact]
    public void Equals_SameFields_ReturnsTrue()
    {
        var first = new ShippingAddress("Улица 1", "Город", "123456", "Страна");
        var second = new ShippingAddress("Улица 1", "Город", "123456", "Страна");

        Assert.True(first.Equals(second));
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equals_SameFieldsAfterTrim_ReturnsTrue()
    {
        var first = new ShippingAddress("Улица 1", "Город", "123456", "Страна");
        var second = new ShippingAddress(" Улица 1 ", "Город ", " 123456", "Страна");

        Assert.Equal(first, second);
    }

    [Fact]
    public void Equals_DifferentField_ReturnsFalse()
    {
        var first = new ShippingAddress("Улица 1", "Город", "123456", "Страна");
        var second = new ShippingAddress("Улица 2", "Город", "123456", "Страна");

        Assert.False(first.Equals(second));
        Assert.True(first != second);
    }

    [Fact]
    public void Equals_Null_ReturnsFalse()
    {
        var address = new ShippingAddress("Улица 1", "Город", "123456", "Страна");

        Assert.False(address.Equals(null));
    }

    [Fact]
    public void ToString_ContainsAllParts()
    {
        var text = new ShippingAddress("Улица 1", "Город", "123456", "Страна").ToString();

        Assert.Contains("Улица 1", text);
        Assert.Contains("Город", text);
        Assert.Contains("123456", text);
        Assert.Contains("Страна", text);
    }

    [Fact]
    public void Distinct_RemovesDuplicateAddresses()
    {
        var addresses = new[]
        {
            new ShippingAddress("Улица 1", "Город", "123456", "Страна"),
            new ShippingAddress("Улица 1", "Город", "123456", "Страна"),
            new ShippingAddress("Улица 2", "Город", "123456", "Страна"),
        };

        Assert.Equal(2, addresses.Distinct().Count());
    }
}
