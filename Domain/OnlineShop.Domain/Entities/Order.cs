using OnlineShop.Domain.Base;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Exceptions;
using OnlineShop.ValueObjects;

namespace OnlineShop.Domain.Entities;

/// Корень агрегата «Заказ». Все изменения позиций и статуса проходят через его методы,
/// поэтому правила нельзя обойти.
public class Order : Entity<Guid>
{
    private readonly List<OrderItem> _items = new();

    /// Идентификатор покупателя из другого сервиса (внешнего ключа в базе нет).
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Currency Currency { get; private set; } = null!;
    public decimal TotalAmount { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? SubmittedAt { get; private set; }
    public DateTime? PaidAt { get; private set; }
    public DateTime? ShippedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public DateTime? RefundedAt { get; private set; }
    public ShippingAddress? ShippingAddress { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public bool IsSubmitted => SubmittedAt is not null;

    protected Order() { }

    /// <summary>Создаёт новый пустой заказ в статусе Pending с новым идентификатором.</summary>
    public Order(Guid customerId, Currency currency)
        : this(Guid.NewGuid(), customerId, currency, DateTime.UtcNow) { }

    protected Order(Guid id, Guid customerId, Currency currency, DateTime createdAt)
        : base(id)
    {
        if (customerId == Guid.Empty) throw new ArgumentEmptyGuidException(nameof(customerId));
        CustomerId = customerId;
        Currency = currency ?? throw new ArgumentNullValueException(nameof(currency));
        CreatedAt = createdAt;
        Status = OrderStatus.Pending;
        TotalAmount = 0m;
    }

    public bool BelongsTo(Guid customerId) => CustomerId == customerId;

    // ---------- сценарии покупателя ----------

    /// <summary>Добавляет товар. Нельзя, если заказ уже оформлен. Тот же товар увеличивает количество в существующей позиции.</summary>
    public OrderItem AddItem(Guid productId, ProductName productName, Money unitPrice, Quantity quantity)
    {
        EnsureEditable();
        if (productId == Guid.Empty) throw new ArgumentEmptyGuidException(nameof(productId));
        if (productName == null) throw new ArgumentNullValueException(nameof(productName));
        if (unitPrice == null) throw new ArgumentNullValueException(nameof(unitPrice));
        if (quantity == null) throw new ArgumentNullValueException(nameof(quantity));

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
        {
            item = new OrderItem(productId, productName, unitPrice, quantity);
            _items.Add(item);
        }
        else
        {
            item.IncreaseQuantity(quantity);
        }

        RecalculateTotal();
        return item;
    }

    /// <summary>Удаляет товар из заказа. Нельзя, если заказ оформлен или товара в нём нет.</summary>
    public void RemoveItem(Guid productId)
    {
        EnsureEditable();

        var item = _items.FirstOrDefault(i => i.ProductId == productId)
                   ?? throw new OrderItemNotFoundException(Id, productId);

        _items.Remove(item);
        RecalculateTotal();
    }

    /// <summary>Указывает адрес доставки. Менять адрес можно только до оформления.</summary>
    public void SetShippingAddress(ShippingAddress address)
    {
        EnsureEditable();
        ShippingAddress = address ?? throw new ArgumentNullValueException(nameof(address));
    }

    /// <summary>Оформляет заказ. Корзина должна быть не пустой, адрес доставки указан.</summary>
    public void Submit()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOrderStatusTransitionException(Id, Status, OrderStatus.Submitted);
        if (_items.Count == 0)
            throw new EmptyOrderException(Id);
        if (ShippingAddress is null)
            throw new ShippingAddressRequiredException(Id);

        Status = OrderStatus.Submitted;
        SubmittedAt = DateTime.UtcNow;
    }

    /// <summary>Отменяет заказ. Можно, только если он в ожидании (Pending) или оформлен (Submitted).</summary>
    public void Cancel()
    {
        if (Status != OrderStatus.Pending && Status != OrderStatus.Submitted)
            throw new OrderCannotBeCancelledException(Id, Status);

        Status = OrderStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
    }

    /// <summary>Статус заказа доступен покупателю, только если заказ был оформлен.</summary>
    public OrderStatus GetStatusForCustomer()
    {
        if (!IsSubmitted)
            throw new OrderNotSubmittedException(Id);
        return Status;
    }

    // ---------- дальнейший жизненный цикл (для сервисов оплаты и доставки) ----------

    public void MarkPaid()
    {
        EnsureTransition(Status == OrderStatus.Submitted, OrderStatus.Paid);
        Status = OrderStatus.Paid;
        PaidAt = DateTime.UtcNow;
    }

    public void MarkShipped()
    {
        EnsureTransition(Status == OrderStatus.Paid, OrderStatus.Shipped);
        Status = OrderStatus.Shipped;
        ShippedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        EnsureTransition(Status == OrderStatus.Shipped, OrderStatus.Completed);
        Status = OrderStatus.Completed;
    }

    public void Refund()
    {
        EnsureTransition(
            Status is OrderStatus.Paid or OrderStatus.Shipped or OrderStatus.Completed,
            OrderStatus.Refunded);
        Status = OrderStatus.Refunded;
        RefundedAt = DateTime.UtcNow;
    }

    // ---------- вспомогательное ----------

    private void EnsureEditable()
    {
        if (Status != OrderStatus.Pending)
            throw new OrderNotEditableException(Id, Status);
    }

    private void EnsureTransition(bool allowed, OrderStatus target)
    {
        if (!allowed)
            throw new InvalidOrderStatusTransitionException(Id, Status, target);
    }

    private void RecalculateTotal() => TotalAmount = _items.Sum(i => i.TotalPrice);
}
