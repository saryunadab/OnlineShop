namespace OnlineShop.Domain.Exceptions;

public class EmptyOrderException(Guid orderId)
    : InvalidOperationException($"Order {orderId} cannot be submitted because the cart is empty.");
