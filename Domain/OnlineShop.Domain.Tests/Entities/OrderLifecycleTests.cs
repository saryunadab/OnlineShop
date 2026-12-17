using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Exceptions;

namespace OnlineShop.Domain.Tests.Entities;

/// <summary>Дальнейший жизненный цикл заказа: оплата, отправка, завершение, возврат.</summary>
public class OrderLifecycleTests
{
    [Fact]
    public void FullFlow_PendingToCompleted_PassesAllStatuses()
    {
        // Arrange
        var order = TestData.ReadyOrder();
        Assert.Equal(OrderStatus.Pending, order.Status);

        // Act + Assert
        order.Submit();
        Assert.Equal(OrderStatus.Submitted, order.Status);
        order.MarkPaid();
        Assert.Equal(OrderStatus.Paid, order.Status);
        order.MarkShipped();
        Assert.Equal(OrderStatus.Shipped, order.Status);
        order.Complete();
        Assert.Equal(OrderStatus.Completed, order.Status);
    }

    [Fact]
    public void MarkPaid_SubmittedOrder_SetsPaidAt()
    {
        var order = TestData.SubmittedOrder();

        order.MarkPaid();

        Assert.NotNull(order.PaidAt);
        Assert.True(order.PaidAt >= order.SubmittedAt);
    }

    [Fact]
    public void MarkShipped_PaidOrder_SetsShippedAt()
    {
        var order = TestData.OrderInStatus(OrderStatus.Paid);

        order.MarkShipped();

        Assert.NotNull(order.ShippedAt);
        Assert.True(order.ShippedAt >= order.PaidAt);
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Paid)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Completed)]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Refunded)]
    public void MarkPaid_StatusOtherThanSubmitted_Throws(OrderStatus status)
    {
        var order = TestData.OrderInStatus(status);

        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.MarkPaid());
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Submitted)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Cancelled)]
    public void MarkShipped_StatusOtherThanPaid_Throws(OrderStatus status)
    {
        var order = TestData.OrderInStatus(status);

        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.MarkShipped());
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Submitted)]
    [InlineData(OrderStatus.Paid)]
    [InlineData(OrderStatus.Cancelled)]
    public void Complete_StatusOtherThanShipped_Throws(OrderStatus status)
    {
        var order = TestData.OrderInStatus(status);

        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.Complete());
    }

    [Theory]
    [InlineData(OrderStatus.Paid)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Completed)]
    public void Refund_PaidShippedOrCompleted_ChangesStatusAndSetsRefundedAt(OrderStatus status)
    {
        var order = TestData.OrderInStatus(status);

        order.Refund();

        Assert.Equal(OrderStatus.Refunded, order.Status);
        Assert.NotNull(order.RefundedAt);
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Submitted)]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Refunded)]
    public void Refund_UnpaidOrAlreadyClosed_Throws(OrderStatus status)
    {
        var order = TestData.OrderInStatus(status);

        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.Refund());
    }

    [Fact]
    public void FailedTransition_KeepsStatusAndTimestamp()
    {
        var order = TestData.SubmittedOrder();

        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.MarkShipped());

        Assert.Equal(OrderStatus.Submitted, order.Status);
        Assert.Null(order.ShippedAt);
    }

    [Fact]
    public void TransitionError_ContainsOrderIdAndBothStatuses()
    {
        var order = TestData.SubmittedOrder();

        var ex = Assert.Throws<InvalidOrderStatusTransitionException>(() => order.MarkShipped());

        Assert.Contains(order.Id.ToString(), ex.Message);
        Assert.Contains("Submitted", ex.Message);
        Assert.Contains("Shipped", ex.Message);
    }

    [Fact]
    public void PaidOrder_CannotBeEdited()
    {
        var order = TestData.OrderInStatus(OrderStatus.Paid);

        Assert.Throws<OrderNotEditableException>(() => TestData.AddItem(order));
    }
}
