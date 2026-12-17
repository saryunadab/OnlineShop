using OnlineShop.Application.Models.Base;

namespace OnlineShop.Application.Models.Order;

/// <summary>Создать новый пустой заказ. Если валюта не указана, используется RUB.</summary>
public record class CreateOrderModel(Guid CustomerId, string? Currency) : ICreateModel;
