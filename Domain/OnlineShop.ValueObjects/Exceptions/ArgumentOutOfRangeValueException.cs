namespace OnlineShop.ValueObjects.Exceptions;

public class ArgumentOutOfRangeValueException(string paramName, int value, string message)
    : ArgumentOutOfRangeException(paramName, value, message);
