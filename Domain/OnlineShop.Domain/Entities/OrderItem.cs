using OnlineShop.Domain.Base;
using OnlineShop.Domain.Exceptions;
using OnlineShop.ValueObjects;

namespace OnlineShop.Domain.Entities;

/// <summary>Позиция заказа. Дочерняя сущность агрегата Order, существует только внутри заказа.</summary>
public class OrderItem : Entity<Guid>
{
    /// <summary>Идентификатор товара в другом сервисе (внешнего ключа в базе нет).</summary>
    public Guid ProductId { get; private set; }

    /// <summary>Название товара на момент заказа (копия).</summary>
    public ProductName ProductName { get; private set; } = null!;

    /// <summary>Цена за единицу на момент заказа (копия).</summary>
    public Money UnitPrice { get; private set; } = null!;

    public Quantity Quantity { get; private set; } = null!;

    /// <summary>Вычисляется как цена за единицу, умноженная на количество, в базе не хранится.</summary>
    public decimal TotalPrice => UnitPrice.Value * Quantity.Value;

    protected OrderItem() { }

    internal OrderItem(Guid productId, ProductName productName, Money unitPrice, Quantity quantity)
        : this(Guid.NewGuid(), productId, productName, unitPrice, quantity) { }

    protected OrderItem(Guid id, Guid productId, ProductName productName, Money unitPrice, Quantity quantity)
        : base(id)
    {
        if (productId == Guid.Empty) throw new ArgumentEmptyGuidException(nameof(productId));
        ProductId = productId;
        ProductName = productName ?? throw new ArgumentNullValueException(nameof(productName));
        UnitPrice = unitPrice ?? throw new ArgumentNullValueException(nameof(unitPrice));
        Quantity = quantity ?? throw new ArgumentNullValueException(nameof(quantity));
    }

    internal void IncreaseQuantity(Quantity additional)
    {
        if (additional == null) throw new ArgumentNullValueException(nameof(additional));
        Quantity = new Quantity(Quantity.Value + additional.Value);
    }
}
