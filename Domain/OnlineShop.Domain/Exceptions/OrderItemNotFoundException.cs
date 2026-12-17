namespace OnlineShop.Domain.Exceptions;

public class OrderItemNotFoundException(Guid orderId, Guid productId)
    : InvalidOperationException($"Order {orderId} does not contain product {productId}.");
