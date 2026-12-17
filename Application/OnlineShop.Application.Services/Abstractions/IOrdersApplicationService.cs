using OnlineShop.Application.Models.Order;

namespace OnlineShop.Application.Services.Abstractions;

/// <summary>
/// Сценарии покупателя. Во всех методах null означает, что заказ не найден или принадлежит другому покупателю.
/// Нарушения правил домена (оформленный заказ нельзя менять, корзина пуста и так далее)
/// выбрасываются как доменные исключения.
/// </summary>
public interface IOrdersApplicationService
{
    /// <summary>Создаёт новый пустой заказ.</summary>
    Task<OrderModel?> CreateOrderAsync(CreateOrderModel model, CancellationToken cancellationToken = default);

    Task<OrderModel?> GetOrderAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Все заказы покупателя, от новых к старым. С onlySubmitted показываются только оформленные.</summary>
    Task<IEnumerable<OrderModel>> GetCustomerOrdersAsync(Guid customerId, bool onlySubmitted = false, CancellationToken cancellationToken = default);

    Task<OrderModel?> AddItemAsync(AddOrderItemModel model, CancellationToken cancellationToken = default);

    Task<OrderModel?> RemoveItemAsync(Guid customerId, Guid orderId, Guid productId, CancellationToken cancellationToken = default);

    Task<OrderModel?> SetShippingAddressAsync(Guid customerId, Guid orderId, ShippingAddressModel address, CancellationToken cancellationToken = default);

    Task<OrderModel?> SubmitOrderAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken = default);

    Task<OrderModel?> CancelOrderAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Статус доступен, только если заказ был оформлен, иначе домен бросит OrderNotSubmittedException.</summary>
    Task<OrderStatusModel?> GetOrderStatusAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Адреса из прежних заказов покупателя без повторов, от новых к старым. Из них можно выбрать адрес доставки.</summary>
    Task<IEnumerable<ShippingAddressModel>> GetPreviousAddressesAsync(Guid customerId, CancellationToken cancellationToken = default);
}
