using OnlineShop.ValueObjects.Base;
using OnlineShop.ValueObjects.Validators;

namespace OnlineShop.ValueObjects;

/// <summary>Код валюты: RUB, USD или EUR.</summary>
public class Currency(string code) : ValueObject<string>(new CurrencyValidator(), code)
{
    public static Currency Rub => new("RUB");
    public static Currency Usd => new("USD");
    public static Currency Eur => new("EUR");
}
