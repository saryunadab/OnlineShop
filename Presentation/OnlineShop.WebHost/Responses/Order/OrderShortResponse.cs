namespace OnlineShop.WebHost.Responses.Order
{
    public record class OrderShortResponse(
        Guid Id,
        string Status,
        decimal TotalAmount,
        string Currency,
        DateTime CreatedAt,
        DateTime? SubmittedAt);
}
