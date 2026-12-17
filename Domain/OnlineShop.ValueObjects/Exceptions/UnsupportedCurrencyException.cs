namespace OnlineShop.ValueObjects.Exceptions;

public class UnsupportedCurrencyException(string value, IEnumerable<string> supported)
    : ArgumentException($"Currency \"{value}\" is not supported. Supported currencies: {string.Join(", ", supported)}.")
{
    public string Value => value;
}
