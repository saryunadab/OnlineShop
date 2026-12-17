using OnlineShop.Domain.Enums;

namespace OnlineShop.Domain.Exceptions;

public class OrderNotEditableException(Guid orderId, OrderStatus status)
    : InvalidOperationException($"Order {orderId} cannot be changed because its status is {status}. Only a pending order can be edited.");
