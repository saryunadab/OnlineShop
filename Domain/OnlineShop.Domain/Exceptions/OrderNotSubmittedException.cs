namespace OnlineShop.Domain.Exceptions;

public class OrderNotSubmittedException(Guid orderId)
    : InvalidOperationException($"Order {orderId} has not been submitted yet, so its status is not available.");
