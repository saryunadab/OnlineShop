using OnlineShop.Application.Models.Base;

namespace OnlineShop.Application.Models.Order;

public record class OrderItemModel(
    Guid Id,
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal TotalPrice)
    : IModel<Guid>;
