using OnlineShop.Domain.Enums;

namespace OnlineShop.Domain.Exceptions;

public class InvalidOrderStatusTransitionException(Guid orderId, OrderStatus from, OrderStatus to)
    : InvalidOperationException($"Order {orderId} cannot move from {from} to {to}.");
