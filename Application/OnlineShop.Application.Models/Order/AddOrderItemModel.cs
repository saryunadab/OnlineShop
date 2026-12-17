namespace OnlineShop.Application.Models.Order;

/// <summary>Название и цена товара передаются вместе с запросом: каталог товаров находится в другом сервисе.</summary>
public record class AddOrderItemModel(
    Guid CustomerId,
    Guid OrderId,
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity);
