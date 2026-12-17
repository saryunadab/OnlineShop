using OnlineShop.Application.Models.Base;

namespace OnlineShop.Application.Models.Order;

public record class OrderModel(
    Guid Id,
    Guid CustomerId,
    string Status,
    decimal TotalAmount,
    string Currency,
    DateTime CreatedAt,
    DateTime? SubmittedAt,
    DateTime? PaidAt,
    DateTime? ShippedAt,
    DateTime? CancelledAt,
    DateTime? RefundedAt,
    ShippingAddressModel? ShippingAddress,
    IReadOnlyList<OrderItemModel> Items)
    : IModel<Guid>;
