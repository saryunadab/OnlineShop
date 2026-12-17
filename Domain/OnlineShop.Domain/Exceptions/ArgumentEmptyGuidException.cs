namespace OnlineShop.Domain.Exceptions;

public class ArgumentEmptyGuidException(string paramName)
    : ArgumentException($"Argument \"{paramName}\" must not be an empty identifier.", paramName);
