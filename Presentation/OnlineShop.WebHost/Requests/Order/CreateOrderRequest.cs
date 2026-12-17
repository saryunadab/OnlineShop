namespace OnlineShop.WebHost.Requests.Order
{
    /// <param name="Currency">RUB, USD или EUR. Если не указана, используется RUB.</param>
    public record class CreateOrderRequest(string? Currency);
}
