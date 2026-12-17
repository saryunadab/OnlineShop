namespace OnlineShop.WebHost.Responses.Order
{
    public record class OrderItemResponse(
        Guid Id,
        Guid ProductId,
        string ProductName,
        decimal UnitPrice,
        int Quantity,
        decimal TotalPrice);
}
