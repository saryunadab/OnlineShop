namespace OnlineShop.Domain.Enums;

/// <summary>Pending, затем Submitted, затем Paid, затем Shipped, затем Completed. Отмена и возврат завершают жизненный цикл.</summary>
public enum OrderStatus
{
    Pending,
    Submitted,
    Paid,
    Shipped,
    Completed,
    Cancelled,
    Refunded
}
