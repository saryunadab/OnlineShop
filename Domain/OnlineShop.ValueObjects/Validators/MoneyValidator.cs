using OnlineShop.ValueObjects.Base;
using OnlineShop.ValueObjects.Exceptions;

namespace OnlineShop.ValueObjects.Validators;

public class MoneyValidator : IValidator<decimal>
{
    public static decimal MaxValue => 1_000_000_000m;
    public static int MaxDecimalPlaces => 2;

    public void Validate(decimal value)
    {
        if (value <= 0)
            throw new InvalidMoneyAmountException(value, $"Money amount must be greater than zero, but was {value}.");
        if (value > MaxValue)
            throw new InvalidMoneyAmountException(value, $"Money amount must not exceed {MaxValue}, but was {value}.");
        if (decimal.Round(value, MaxDecimalPlaces) != value)
            throw new InvalidMoneyAmountException(value, $"Money amount must have at most {MaxDecimalPlaces} decimal places, but was {value}.");
    }
}
