using OnlineShop.Domain.Enums;

namespace OnlineShop.Domain.Exceptions;

public class OrderCannotBeCancelledException(Guid orderId, OrderStatus status)
    : InvalidOperationException($"Order {orderId} cannot be cancelled because its status is {status}. Only a pending or submitted order can be cancelled.");
