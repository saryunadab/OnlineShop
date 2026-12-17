using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Exceptions;
using OnlineShop.ValueObjects;
using OnlineShop.ValueObjects.Exceptions;

namespace OnlineShop.Domain.Tests.Entities;

public class OrderAddItemTests
{
    [Fact]
    public void AddItem_ValidItem_AddsItemWithGivenData()
    {
        // Arrange
        var order = TestData.NewOrder();
        var productId = Guid.NewGuid();

        // Act
        var item = order.AddItem(productId, new ProductName("Мышь"), new Money(1500.50m), new Quantity(2));

        // Assert
        Assert.Same(item, Assert.Single(order.Items));
        Assert.Equal(productId, item.ProductId);
        Assert.Equal("Мышь", item.ProductName.Value);
        Assert.Equal(1500.50m, item.UnitPrice.Value);
        Assert.Equal(2, item.Quantity.Value);
        Assert.NotEqual(Guid.Empty, item.Id);
    }

    [Fact]
    public void AddItem_ItemTotalPrice_IsUnitPriceTimesQuantity()
    {
        var order = TestData.NewOrder();

        var item = TestData.AddItem(order, price: 199.99m, quantity: 3);

        Assert.Equal(599.97m, item.TotalPrice);
    }

    [Fact]
    public void AddItem_UpdatesTotalAmount()
    {
        // Arrange
        var order = TestData.NewOrder();

        // Act
        TestData.AddItem(order, price: 100m, quantity: 2);
        TestData.AddItem(order, price: 50.25m, quantity: 1);

        // Assert
        Assert.Equal(250.25m, order.TotalAmount);
    }

    [Fact]
    public void AddItem_DifferentProducts_CreatesSeparateItems()
    {
        var order = TestData.NewOrder();

        var first = TestData.AddItem(order);
        var second = TestData.AddItem(order);

        Assert.Equal(2, order.Items.Count);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void AddItem_SameProductTwice_IncreasesQuantityInsteadOfAddingSecondItem()
    {
        // Arrange
        var order = TestData.NewOrder();
        var productId = Guid.NewGuid();
        TestData.AddItem(order, productId, price: 100m, quantity: 2);

        // Act
        var item = TestData.AddItem(order, productId, price: 100m, quantity: 3);

        // Assert
        Assert.Single(order.Items);
        Assert.Equal(5, item.Quantity.Value);
        Assert.Equal(500m, order.TotalAmount);
    }

    [Fact]
    public void AddItem_SameProductTwice_KeepsPriceOfFirstAddition()
    {
        var order = TestData.NewOrder();
        var productId = Guid.NewGuid();
        TestData.AddItem(order, productId, price: 100m, quantity: 1);

        var item = TestData.AddItem(order, productId, price: 999m, quantity: 1);

        Assert.Equal(100m, item.UnitPrice.Value);
        Assert.Equal(200m, order.TotalAmount);
    }

    [Fact]
    public void AddItem_QuantityAfterMergeAboveMaximum_ThrowsAndKeepsItem()
    {
        // Arrange
        var order = TestData.NewOrder();
        var productId = Guid.NewGuid();
        TestData.AddItem(order, productId, quantity: 1000);

        // Act
        Assert.Throws<ArgumentOutOfRangeValueException>(() => TestData.AddItem(order, productId, quantity: 1));

        // Assert
        Assert.Equal(1000, Assert.Single(order.Items).Quantity.Value);
    }

    [Fact]
    public void AddItem_EmptyProductId_Throws()
    {
        var order = TestData.NewOrder();

        Assert.Throws<ArgumentEmptyGuidException>(
            () => order.AddItem(Guid.Empty, new ProductName("Мышь"), new Money(10m), new Quantity(1)));
    }

    [Fact]
    public void AddItem_NullProductName_Throws()
    {
        var order = TestData.NewOrder();

        Assert.Throws<ArgumentNullValueException>(
            () => order.AddItem(Guid.NewGuid(), null!, new Money(10m), new Quantity(1)));
    }

    [Fact]
    public void AddItem_NullPrice_Throws()
    {
        var order = TestData.NewOrder();

        Assert.Throws<ArgumentNullValueException>(
            () => order.AddItem(Guid.NewGuid(), new ProductName("Мышь"), null!, new Quantity(1)));
    }

    [Fact]
    public void AddItem_NullQuantity_Throws()
    {
        var order = TestData.NewOrder();

        Assert.Throws<ArgumentNullValueException>(
            () => order.AddItem(Guid.NewGuid(), new ProductName("Мышь"), new Money(10m), null!));
    }

    [Fact]
    public void AddItem_SubmittedOrder_ThrowsAndKeepsOrderUnchanged()
    {
        // Arrange
        var order = TestData.SubmittedOrder();
        var totalBefore = order.TotalAmount;

        // Act
        Assert.Throws<OrderNotEditableException>(() => TestData.AddItem(order));

        // Assert
        Assert.Single(order.Items);
        Assert.Equal(totalBefore, order.TotalAmount);
    }

    [Theory]
    [InlineData(OrderStatus.Submitted)]
    [InlineData(OrderStatus.Paid)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Completed)]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Refunded)]
    public void AddItem_AnyNonPendingStatus_Throws(OrderStatus status)
    {
        var order = TestData.OrderInStatus(status);

        Assert.Throws<OrderNotEditableException>(() => TestData.AddItem(order));
    }

    [Fact]
    public void AddItem_ErrorMessage_ContainsOrderIdAndStatus()
    {
        var order = TestData.SubmittedOrder();

        var ex = Assert.Throws<OrderNotEditableException>(() => TestData.AddItem(order));

        Assert.Contains(order.Id.ToString(), ex.Message);
        Assert.Contains("Submitted", ex.Message);
    }
}
