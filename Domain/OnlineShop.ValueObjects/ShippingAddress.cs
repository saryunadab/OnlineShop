using OnlineShop.ValueObjects.Exceptions;

namespace OnlineShop.ValueObjects;

/// <summary>
/// Адрес доставки. Объект-значение из нескольких полей: два адреса с одинаковыми полями равны.
/// В базе хранится как owned type в таблице ShippingAddresses.
/// </summary>
public sealed class ShippingAddress : IEquatable<ShippingAddress>
{
    public static int MaxStreetLength => 200;
    public static int MaxCityLength => 100;
    public static int MaxZipCodeLength => 20;
    public static int MaxCountryLength => 100;

    public string Street { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public string ZipCode { get; private set; } = null!;
    public string Country { get; private set; } = null!;

    private ShippingAddress() { }

    public ShippingAddress(string street, string city, string zipCode, string country)
    {
        Street = Require(street, nameof(street), MaxStreetLength);
        City = Require(city, nameof(city), MaxCityLength);
        ZipCode = Require(zipCode, nameof(zipCode), MaxZipCodeLength);
        Country = Require(country, nameof(country), MaxCountryLength);
    }

    private static string Require(string value, string paramName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException(paramName);

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
            throw new ArgumentLongValueException(paramName, trimmed, maxLength);

        return trimmed;
    }

    public bool Equals(ShippingAddress? other)
        => other is not null
           && Street == other.Street
           && City == other.City
           && ZipCode == other.ZipCode
           && Country == other.Country;

    public override bool Equals(object? obj) => Equals(obj as ShippingAddress);

    public override int GetHashCode() => HashCode.Combine(Street, City, ZipCode, Country);

    public override string ToString() => $"{Street}, {City}, {ZipCode}, {Country}";

    public static bool operator ==(ShippingAddress? left, ShippingAddress? right) => Equals(left, right);
    public static bool operator !=(ShippingAddress? left, ShippingAddress? right) => !Equals(left, right);
}
