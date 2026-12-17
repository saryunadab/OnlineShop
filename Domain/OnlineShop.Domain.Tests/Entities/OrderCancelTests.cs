using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Exceptions;

namespace OnlineShop.Domain.Tests.Entities;

public class OrderCancelTests
{
    [Fact]
    public void Cancel_PendingOrder_ChangesStatusToCancelled()
    {
        var order = TestData.NewOrder();

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.NotNull(order.CancelledAt);
    }

    [Fact]
    public void Cancel_SubmittedOrder_ChangesStatusToCancelled()
    {
        var order = TestData.SubmittedOrder();

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.NotNull(order.CancelledAt);
        Assert.True(order.CancelledAt >= order.SubmittedAt);
    }

    [Theory]
    [InlineData(OrderStatus.Paid)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Completed)]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Refunded)]
    public void Cancel_StatusOtherThanPendingOrSubmitted_Throws(OrderStatus status)
    {
        var order = TestData.OrderInStatus(status);

        Assert.Throws<OrderCannotBeCancelledException>(() => order.Cancel());
    }

    [Theory]
    [InlineData(OrderStatus.Paid)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Completed)]
    [InlineData(OrderStatus.Refunded)]
    public void Cancel_Rejected_KeepsStatusAndDoesNotSetCancelledAt(OrderStatus status)
    {
        var order = TestData.OrderInStatus(status);

        Assert.Throws<OrderCannotBeCancelledException>(() => order.Cancel());

        Assert.Equal(status, order.Status);
        Assert.Null(order.CancelledAt);
    }

    [Fact]
    public void Cancel_Twice_ThrowsOnSecondCall()
    {
        var order = TestData.NewOrder();
        order.Cancel();

        Assert.Throws<OrderCannotBeCancelledException>(() => order.Cancel());
    }

    [Fact]
    public void Cancel_ErrorMessage_ContainsOrderIdAndStatus()
    {
        var order = TestData.OrderInStatus(OrderStatus.Shipped);

        var ex = Assert.Throws<OrderCannotBeCancelledException>(() => order.Cancel());

        Assert.Contains(order.Id.ToString(), ex.Message);
        Assert.Contains("Shipped", ex.Message);
    }

    [Fact]
    public void Cancel_PendingOrder_CannotBeSubmittedAfterwards()
    {
        var order = TestData.ReadyOrder();
        order.Cancel();

        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.Submit());
    }

    [Fact]
    public void Cancel_PendingOrder_CannotBeEditedAfterwards()
    {
        var order = TestData.NewOrder();
        order.Cancel();

        Assert.Throws<OrderNotEditableException>(() => TestData.AddItem(order));
    }

    [Fact]
    public void Cancel_KeepsItemsAndTotal()
    {
        var order = TestData.SubmittedOrder();
        var total = order.TotalAmount;

        order.Cancel();

        Assert.Single(order.Items);
        Assert.Equal(total, order.TotalAmount);
    }
}
