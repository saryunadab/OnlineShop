namespace OnlineShop.Application.Models.Order;

public record class OrderStatusModel(
    Guid OrderId,
    string Status,
    DateTime? SubmittedAt,
    DateTime? PaidAt,
    DateTime? ShippedAt,
    DateTime? CancelledAt,
    DateTime? RefundedAt);
