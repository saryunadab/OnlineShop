using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Exceptions;

namespace OnlineShop.Domain.Tests.Entities;

public class OrderSubmitTests
{
    [Fact]
    public void Submit_ItemsAndAddressPresent_ChangesStatusToSubmitted()
    {
        // Arrange
        var order = TestData.ReadyOrder();

        // Act
        order.Submit();

        // Assert
        Assert.Equal(OrderStatus.Submitted, order.Status);
        Assert.True(order.IsSubmitted);
    }

    [Fact]
    public void Submit_SetsSubmittedAt()
    {
        var order = TestData.ReadyOrder();
        var before = DateTime.UtcNow;

        order.Submit();

        Assert.NotNull(order.SubmittedAt);
        Assert.True(order.SubmittedAt >= before);
        Assert.True(order.SubmittedAt >= order.CreatedAt);
    }

    [Fact]
    public void Submit_EmptyCart_ThrowsAndStaysPending()
    {
        // Arrange
        var order = TestData.NewOrder();
        order.SetShippingAddress(TestData.NewAddress());

        // Act
        Assert.Throws<EmptyOrderException>(() => order.Submit());

        // Assert
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Null(order.SubmittedAt);
    }

    [Fact]
    public void Submit_NoShippingAddress_ThrowsAndStaysPending()
    {
        // Arrange
        var order = TestData.NewOrder();
        TestData.AddItem(order);

        // Act
        Assert.Throws<ShippingAddressRequiredException>(() => order.Submit());

        // Assert
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Null(order.SubmittedAt);
    }

    [Fact]
    public void Submit_EmptyCartAndNoAddress_ReportsEmptyCartFirst()
    {
        var order = TestData.NewOrder();

        Assert.Throws<EmptyOrderException>(() => order.Submit());
    }

    [Fact]
    public void Submit_AllItemsRemovedBeforehand_Throws()
    {
        var order = TestData.NewOrder();
        var productId = Guid.NewGuid();
        TestData.AddItem(order, productId);
        order.SetShippingAddress(TestData.NewAddress());
        order.RemoveItem(productId);

        Assert.Throws<EmptyOrderException>(() => order.Submit());
    }

    [Fact]
    public void Submit_Twice_ThrowsInvalidTransition()
    {
        var order = TestData.SubmittedOrder();

        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.Submit());
    }

    [Fact]
    public void Submit_CancelledOrder_Throws()
    {
        var order = TestData.OrderInStatus(OrderStatus.Cancelled);

        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.Submit());
    }

    [Fact]
    public void Submit_KeepsTotalAmount()
    {
        var order = TestData.NewOrder();
        TestData.AddItem(order, price: 123.45m, quantity: 2);
        order.SetShippingAddress(TestData.NewAddress());

        order.Submit();

        Assert.Equal(246.90m, order.TotalAmount);
    }

    [Fact]
    public void Submit_ErrorMessages_ContainOrderId()
    {
        var empty = TestData.NewOrder();
        var noAddress = TestData.NewOrder();
        TestData.AddItem(noAddress);

        var emptyError = Assert.Throws<EmptyOrderException>(() => empty.Submit());
        var addressError = Assert.Throws<ShippingAddressRequiredException>(() => noAddress.Submit());

        Assert.Contains(empty.Id.ToString(), emptyError.Message);
        Assert.Contains(noAddress.Id.ToString(), addressError.Message);
    }
}
