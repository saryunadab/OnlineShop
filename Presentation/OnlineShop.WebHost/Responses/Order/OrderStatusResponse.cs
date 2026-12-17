namespace OnlineShop.WebHost.Responses.Order
{
    public record class OrderStatusResponse(
        Guid OrderId,
        string Status,
        DateTime? SubmittedAt,
        DateTime? PaidAt,
        DateTime? ShippedAt,
        DateTime? CancelledAt,
        DateTime? RefundedAt);
}
