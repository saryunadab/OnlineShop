using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;
using OnlineShop.ValueObjects;

namespace OnlineShop.Domain.Tests;

/// <summary>Фабричные методы, чтобы тесты не повторяли подготовку данных.</summary>
internal static class TestData
{
    public static readonly Guid CustomerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid OtherCustomerId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static Order NewOrder(Guid? customerId = null, string currency = "RUB")
        => new(customerId ?? CustomerId, new Currency(currency));

    public static ShippingAddress NewAddress(
        string street = "ул. Ленина, д. 1, кв. 5",
        string city = "Новосибирск",
        string zipCode = "630000",
        string country = "Россия")
        => new(street, city, zipCode, country);

    public static OrderItem AddItem(
        Order order,
        Guid? productId = null,
        string name = "Ноутбук",
        decimal price = 50000m,
        int quantity = 1)
        => order.AddItem(productId ?? Guid.NewGuid(), new ProductName(name), new Money(price), new Quantity(quantity));

    /// <summary>Заказ с одной позицией и адресом, готовый к оформлению.</summary>
    public static Order ReadyOrder()
    {
        var order = NewOrder();
        AddItem(order);
        order.SetShippingAddress(NewAddress());
        return order;
    }

    public static Order SubmittedOrder()
    {
        var order = ReadyOrder();
        order.Submit();
        return order;
    }

    /// <summary>Заказ в нужном статусе, пройденном обычным путём через методы агрегата.</summary>
    public static Order OrderInStatus(OrderStatus status)
    {
        var order = ReadyOrder();
        switch (status)
        {
            case OrderStatus.Pending:
                break;
            case OrderStatus.Submitted:
                order.Submit();
                break;
            case OrderStatus.Paid:
                order.Submit(); order.MarkPaid();
                break;
            case OrderStatus.Shipped:
                order.Submit(); order.MarkPaid(); order.MarkShipped();
                break;
            case OrderStatus.Completed:
                order.Submit(); order.MarkPaid(); order.MarkShipped(); order.Complete();
                break;
            case OrderStatus.Cancelled:
                order.Cancel();
                break;
            case OrderStatus.Refunded:
                order.Submit(); order.MarkPaid(); order.Refund();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(status));
        }
        return order;
    }
}
