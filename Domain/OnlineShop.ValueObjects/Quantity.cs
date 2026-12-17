using OnlineShop.ValueObjects.Base;
using OnlineShop.ValueObjects.Validators;

namespace OnlineShop.ValueObjects;

/// <summary>Количество единиц товара в позиции заказа: целое число от 1 до 1000.</summary>
public class Quantity(int value) : ValueObject<int>(new QuantityValidator(), value);
