using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Exceptions;

namespace OnlineShop.Domain.Tests.Entities;

public class OrderRemoveItemTests
{
    [Fact]
    public void RemoveItem_ExistingProduct_RemovesItem()
    {
        // Arrange
        var order = TestData.NewOrder();
        var productId = Guid.NewGuid();
        TestData.AddItem(order, productId);

        // Act
        order.RemoveItem(productId);

        // Assert
        Assert.Empty(order.Items);
    }

    [Fact]
    public void RemoveItem_LastItem_ResetsTotalToZero()
    {
        var order = TestData.NewOrder();
        var productId = Guid.NewGuid();
        TestData.AddItem(order, productId, price: 300m, quantity: 2);

        order.RemoveItem(productId);

        Assert.Equal(0m, order.TotalAmount);
    }

    [Fact]
    public void RemoveItem_OneOfTwo_KeepsOtherAndRecalculatesTotal()
    {
        // Arrange
        var order = TestData.NewOrder();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        TestData.AddItem(order, first, price: 100m, quantity: 1);
        TestData.AddItem(order, second, price: 40m, quantity: 2);

        // Act
        order.RemoveItem(first);

        // Assert
        Assert.Equal(second, Assert.Single(order.Items).ProductId);
        Assert.Equal(80m, order.TotalAmount);
    }

    [Fact]
    public void RemoveItem_ProductNotInOrder_Throws()
    {
        var order = TestData.NewOrder();
        TestData.AddItem(order);

        Assert.Throws<OrderItemNotFoundException>(() => order.RemoveItem(Guid.NewGuid()));
    }

    [Fact]
    public void RemoveItem_ProductNotInOrder_DoesNotChangeOrder()
    {
        var order = TestData.NewOrder();
        TestData.AddItem(order, price: 70m, quantity: 1);

        Assert.Throws<OrderItemNotFoundException>(() => order.RemoveItem(Guid.NewGuid()));

        Assert.Single(order.Items);
        Assert.Equal(70m, order.TotalAmount);
    }

    [Fact]
    public void RemoveItem_ErrorMessage_ContainsOrderAndProductIds()
    {
        var order = TestData.NewOrder();
        var productId = Guid.NewGuid();

        var ex = Assert.Throws<OrderItemNotFoundException>(() => order.RemoveItem(productId));

        Assert.Contains(order.Id.ToString(), ex.Message);
        Assert.Contains(productId.ToString(), ex.Message);
    }

    [Fact]
    public void RemoveItem_EmptyOrder_Throws()
    {
        var order = TestData.NewOrder();

        Assert.Throws<OrderItemNotFoundException>(() => order.RemoveItem(Guid.NewGuid()));
    }

    [Fact]
    public void RemoveItem_SubmittedOrder_ThrowsAndKeepsItem()
    {
        // Arrange
        var order = TestData.SubmittedOrder();
        var productId = order.Items.Single().ProductId;

        // Act
        Assert.Throws<OrderNotEditableException>(() => order.RemoveItem(productId));

        // Assert
        Assert.Single(order.Items);
    }

    [Theory]
    [InlineData(OrderStatus.Paid)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Cancelled)]
    public void RemoveItem_NonPendingStatus_Throws(OrderStatus status)
    {
        var order = TestData.OrderInStatus(status);
        var productId = order.Items.Single().ProductId;

        Assert.Throws<OrderNotEditableException>(() => order.RemoveItem(productId));
    }

    [Fact]
    public void RemoveItem_ThenAddSameProduct_CreatesFreshItem()
    {
        var order = TestData.NewOrder();
        var productId = Guid.NewGuid();
        TestData.AddItem(order, productId, quantity: 5);
        order.RemoveItem(productId);

        var item = TestData.AddItem(order, productId, quantity: 1);

        Assert.Equal(1, item.Quantity.Value);
        Assert.Single(order.Items);
    }
}
