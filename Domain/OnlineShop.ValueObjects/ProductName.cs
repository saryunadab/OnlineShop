using OnlineShop.ValueObjects.Base;
using OnlineShop.ValueObjects.Validators;

namespace OnlineShop.ValueObjects;

/// <summary>Название товара на момент заказа (копия из каталога).</summary>
public class ProductName(string name) : ValueObject<string>(new ProductNameValidator(), name);
