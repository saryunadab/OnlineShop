using OnlineShop.ValueObjects.Base;
using OnlineShop.ValueObjects.Exceptions;

namespace OnlineShop.ValueObjects.Validators;

public class QuantityValidator : IValidator<int>
{
    public static int MinValue => 1;
    public static int MaxValue => 1000;

    public void Validate(int value)
    {
        if (value < MinValue || value > MaxValue)
            throw new ArgumentOutOfRangeValueException(nameof(value), value,
                $"Quantity must be between {MinValue} and {MaxValue}, but was {value}.");
    }
}
