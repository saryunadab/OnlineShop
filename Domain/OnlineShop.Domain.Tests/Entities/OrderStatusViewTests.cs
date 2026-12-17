using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Exceptions;

namespace OnlineShop.Domain.Tests.Entities;

public class OrderStatusViewTests
{
    [Fact]
    public void GetStatusForCustomer_PendingOrder_Throws()
    {
        var order = TestData.NewOrder();

        Assert.Throws<OrderNotSubmittedException>(() => order.GetStatusForCustomer());
    }

    [Fact]
    public void GetStatusForCustomer_SubmittedOrder_ReturnsSubmitted()
    {
        var order = TestData.SubmittedOrder();

        Assert.Equal(OrderStatus.Submitted, order.GetStatusForCustomer());
    }

    [Theory]
    [InlineData(OrderStatus.Submitted)]
    [InlineData(OrderStatus.Paid)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Completed)]
    [InlineData(OrderStatus.Refunded)]
    public void GetStatusForCustomer_SubmittedAtSomePoint_ReturnsCurrentStatus(OrderStatus status)
    {
        var order = TestData.OrderInStatus(status);

        Assert.Equal(status, order.GetStatusForCustomer());
    }

    [Fact]
    public void GetStatusForCustomer_CancelledAfterSubmit_ReturnsCancelled()
    {
        var order = TestData.SubmittedOrder();
        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.GetStatusForCustomer());
    }

    [Fact]
    public void GetStatusForCustomer_CancelledBeforeSubmit_Throws()
    {
        var order = TestData.NewOrder();
        order.Cancel();

        Assert.Throws<OrderNotSubmittedException>(() => order.GetStatusForCustomer());
    }

    [Fact]
    public void GetStatusForCustomer_ErrorMessage_ContainsOrderId()
    {
        var order = TestData.NewOrder();

        var ex = Assert.Throws<OrderNotSubmittedException>(() => order.GetStatusForCustomer());

        Assert.Contains(order.Id.ToString(), ex.Message);
    }

    [Fact]
    public void IsSubmitted_FalseBeforeSubmitTrueAfter()
    {
        var order = TestData.ReadyOrder();
        Assert.False(order.IsSubmitted);

        order.Submit();

        Assert.True(order.IsSubmitted);
    }
}
