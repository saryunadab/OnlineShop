namespace OnlineShop.ValueObjects.Exceptions;

public class InvalidMoneyAmountException(decimal value, string message)
    : ArgumentOutOfRangeException(nameof(value), value, message);
