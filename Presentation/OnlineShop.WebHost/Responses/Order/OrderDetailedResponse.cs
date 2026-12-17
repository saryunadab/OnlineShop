namespace OnlineShop.WebHost.Responses.Order
{
    public record class OrderDetailedResponse(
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
        ShippingAddressResponse? ShippingAddress,
        IEnumerable<OrderItemResponse> Items);
}
