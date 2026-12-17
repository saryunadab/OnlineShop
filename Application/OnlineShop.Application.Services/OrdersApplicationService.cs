using AutoMapper;
using OnlineShop.Application.Models.Order;
using OnlineShop.Application.Services.Abstractions;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Repositories.Abstractions;
using OnlineShop.ValueObjects;

namespace OnlineShop.Application.Services;

public class OrdersApplicationService(IOrderRepository orderRepository, IMapper mapper) : IOrdersApplicationService
{
    public async Task<OrderModel?> CreateOrderAsync(CreateOrderModel model, CancellationToken cancellationToken = default)
    {
        var currency = new Currency(model.Currency ?? Currency.Rub.Value);
        var order = new Order(model.CustomerId, currency);

        var created = await orderRepository.AddAsync(order, cancellationToken);
        return created is null ? null : mapper.Map<OrderModel>(created);
    }

    public async Task<OrderModel?> GetOrderAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await LoadOwnedOrderAsync(customerId, orderId, cancellationToken);
        return order is null ? null : mapper.Map<OrderModel>(order);
    }

    public async Task<IEnumerable<OrderModel>> GetCustomerOrdersAsync(
        Guid customerId, bool onlySubmitted = false, CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetByCustomerIdAsync(customerId, cancellationToken, asNoTracking: true);

        return orders
            .Where(order => !onlySubmitted || order.IsSubmitted)
            .Select(order => mapper.Map<OrderModel>(order))
            .ToList();
    }

    public async Task<OrderModel?> AddItemAsync(AddOrderItemModel model, CancellationToken cancellationToken = default)
    {
        var order = await LoadOwnedOrderAsync(model.CustomerId, model.OrderId, cancellationToken);
        if (order is null)
            return null;

        order.AddItem(
            model.ProductId,
            new ProductName(model.ProductName),
            new Money(model.UnitPrice),
            new Quantity(model.Quantity));

        await orderRepository.UpdateAsync(order, cancellationToken);
        return mapper.Map<OrderModel>(order);
    }

    public async Task<OrderModel?> RemoveItemAsync(
        Guid customerId, Guid orderId, Guid productId, CancellationToken cancellationToken = default)
    {
        var order = await LoadOwnedOrderAsync(customerId, orderId, cancellationToken);
        if (order is null)
            return null;

        order.RemoveItem(productId);

        await orderRepository.UpdateAsync(order, cancellationToken);
        return mapper.Map<OrderModel>(order);
    }

    public async Task<OrderModel?> SetShippingAddressAsync(
        Guid customerId, Guid orderId, ShippingAddressModel address, CancellationToken cancellationToken = default)
    {
        var order = await LoadOwnedOrderAsync(customerId, orderId, cancellationToken);
        if (order is null)
            return null;

        order.SetShippingAddress(new ShippingAddress(address.Street, address.City, address.ZipCode, address.Country));

        await orderRepository.UpdateAsync(order, cancellationToken);
        return mapper.Map<OrderModel>(order);
    }

    public async Task<OrderModel?> SubmitOrderAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await LoadOwnedOrderAsync(customerId, orderId, cancellationToken);
        if (order is null)
            return null;

        order.Submit();

        await orderRepository.UpdateAsync(order, cancellationToken);
        return mapper.Map<OrderModel>(order);
    }

    public async Task<OrderModel?> CancelOrderAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await LoadOwnedOrderAsync(customerId, orderId, cancellationToken);
        if (order is null)
            return null;

        order.Cancel();

        await orderRepository.UpdateAsync(order, cancellationToken);
        return mapper.Map<OrderModel>(order);
    }

    public async Task<OrderStatusModel?> GetOrderStatusAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await LoadOwnedOrderAsync(customerId, orderId, cancellationToken);
        if (order is null)
            return null;

        // Домен проверяет правило: статус виден, только если заказ был оформлен
        order.GetStatusForCustomer();
        return mapper.Map<OrderStatusModel>(order);
    }

    public async Task<IEnumerable<ShippingAddressModel>> GetPreviousAddressesAsync(
        Guid customerId, CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetByCustomerIdAsync(customerId, cancellationToken, asNoTracking: true);

        // Заказы идут от новых к старым, Distinct оставляет первое вхождение, значит, свежие адреса будут первыми
        return orders
            .Where(order => order.ShippingAddress is not null)
            .Select(order => order.ShippingAddress!)
            .Distinct()
            .Select(address => mapper.Map<ShippingAddressModel>(address))
            .ToList();
    }

    /// <summary>Заказ чужого покупателя ведёт себя как несуществующий, чтобы не раскрывать его наличие.</summary>
    private async Task<Order?> LoadOwnedOrderAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
        return order is not null && order.BelongsTo(customerId) ? order : null;
    }
}
