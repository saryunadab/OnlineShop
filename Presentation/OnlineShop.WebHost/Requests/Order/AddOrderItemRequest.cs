namespace OnlineShop.WebHost.Requests.Order
{
    /// <summary>Название и цена товара берутся из каталога (другой сервис) и копируются в заказ.</summary>
    public record class AddOrderItemRequest(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity);
}
