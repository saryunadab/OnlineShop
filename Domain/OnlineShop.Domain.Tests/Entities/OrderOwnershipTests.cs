using OnlineShop.Domain.Entities;

namespace OnlineShop.Domain.Tests.Entities;

public class OrderOwnershipTests
{
    [Fact]
    public void BelongsTo_OwnerId_ReturnsTrue()
    {
        var order = TestData.NewOrder(TestData.CustomerId);

        Assert.True(order.BelongsTo(TestData.CustomerId));
    }

    [Fact]
    public void BelongsTo_OtherCustomerId_ReturnsFalse()
    {
        var order = TestData.NewOrder(TestData.CustomerId);

        Assert.False(order.BelongsTo(TestData.OtherCustomerId));
    }

    [Fact]
    public void BelongsTo_EmptyId_ReturnsFalse()
    {
        var order = TestData.NewOrder();

        Assert.False(order.BelongsTo(Guid.Empty));
    }

    [Fact]
    public void TwoOrdersOfSameCustomer_AreIndependent()
    {
        // Arrange
        var first = TestData.NewOrder();
        var second = TestData.NewOrder();

        // Act
        TestData.AddItem(first, price: 100m);

        // Assert
        Assert.Single(first.Items);
        Assert.Empty(second.Items);
        Assert.Equal(0m, second.TotalAmount);
    }

    [Fact]
    public void CustomerId_IsNotChangedByOperations()
    {
        var order = TestData.SubmittedOrder();
        order.Cancel();

        Assert.Equal(TestData.CustomerId, order.CustomerId);
    }
}
