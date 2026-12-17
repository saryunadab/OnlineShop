namespace OnlineShop.Domain.Exceptions;

public class ShippingAddressRequiredException(Guid orderId)
    : InvalidOperationException($"Order {orderId} cannot be submitted because the shipping address is not specified.");
