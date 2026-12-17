using OnlineShop.ValueObjects.Base;
using OnlineShop.ValueObjects.Validators;

namespace OnlineShop.ValueObjects;

/// <summary>Денежная сумма больше нуля, не более двух знаков после запятой.</summary>
public class Money(decimal amount) : ValueObject<decimal>(new MoneyValidator(), amount);
