using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Exceptions;
using OnlineShop.ValueObjects;

namespace OnlineShop.Domain.Tests.Entities;

public class OrderCreationTests
{
    [Fact]
    public void Constructor_ValidData_CreatesPendingEmptyOrder()
    {
        // Act
        var order = TestData.NewOrder();

        // Assert
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(TestData.CustomerId, order.CustomerId);
        Assert.Equal("RUB", order.Currency.Value);
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.TotalAmount);
        Assert.Null(order.ShippingAddress);
    }

    [Fact]
    public void Constructor_GeneratesNonEmptyId()
    {
        Assert.NotEqual(Guid.Empty, TestData.NewOrder().Id);
    }

    [Fact]
    public void Constructor_TwoOrders_HaveDifferentIds()
    {
        Assert.NotEqual(TestData.NewOrder().Id, TestData.NewOrder().Id);
    }

    [Fact]
    public void Constructor_SetsCreatedAtToCurrentUtcTime()
    {
        // Arrange
        var before = DateTime.UtcNow;

        // Act
        var order = TestData.NewOrder();

        // Assert
        Assert.True(order.CreatedAt >= before);
        Assert.True(order.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_NewOrder_HasNoOtherTimestamps()
    {
        var order = TestData.NewOrder();

        Assert.Null(order.SubmittedAt);
        Assert.Null(order.PaidAt);
        Assert.Null(order.ShippedAt);
        Assert.Null(order.CancelledAt);
        Assert.Null(order.RefundedAt);
        Assert.False(order.IsSubmitted);
    }

    [Theory]
    [InlineData("RUB")]
    [InlineData("USD")]
    [InlineData("EUR")]
    public void Constructor_SupportedCurrency_KeepsCurrency(string code)
    {
        Assert.Equal(code, TestData.NewOrder(currency: code).Currency.Value);
    }

    [Fact]
    public void Constructor_EmptyCustomerId_Throws()
    {
        Assert.Throws<ArgumentEmptyGuidException>(() => new Order(Guid.Empty, Currency.Rub));
    }

    [Fact]
    public void Constructor_NullCurrency_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(() => new Order(TestData.CustomerId, null!));
    }

    [Fact]
    public void Items_ReturnedCollection_CannotBeUsedToChangeOrder()
    {
        // Arrange
        var order = TestData.NewOrder();
        var snapshot = order.Items;

        // Act
        TestData.AddItem(order);

        // Assert: коллекция только для чтения отражает состояние заказа
        Assert.Single(snapshot);
        Assert.IsAssignableFrom<IReadOnlyCollection<OrderItem>>(order.Items);
    }
}
