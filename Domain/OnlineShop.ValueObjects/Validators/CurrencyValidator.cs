using OnlineShop.ValueObjects.Base;
using OnlineShop.ValueObjects.Exceptions;

namespace OnlineShop.ValueObjects.Validators;

public class CurrencyValidator : IValidator<string>
{
    public static IReadOnlyList<string> Supported { get; } = new[] { "RUB", "USD", "EUR" };

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException(nameof(value));
        if (!Supported.Contains(value))
            throw new UnsupportedCurrencyException(value, Supported);
    }
}
