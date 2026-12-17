using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Exceptions;
using OnlineShop.ValueObjects;

namespace OnlineShop.Domain.Tests.Entities;

public class OrderShippingAddressTests
{
    [Fact]
    public void SetShippingAddress_PendingOrder_SetsAddress()
    {
        // Arrange
        var order = TestData.NewOrder();
        var address = TestData.NewAddress();

        // Act
        order.SetShippingAddress(address);

        // Assert
        Assert.Equal(address, order.ShippingAddress);
    }

    [Fact]
    public void SetShippingAddress_SecondTime_ReplacesAddress()
    {
        var order = TestData.NewOrder();
        order.SetShippingAddress(TestData.NewAddress(city: "Москва"));

        order.SetShippingAddress(TestData.NewAddress(city: "Омск"));

        Assert.Equal("Омск", order.ShippingAddress!.City);
    }

    [Fact]
    public void SetShippingAddress_Null_Throws()
    {
        var order = TestData.NewOrder();

        Assert.Throws<ArgumentNullValueException>(() => order.SetShippingAddress(null!));
    }

    [Fact]
    public void SetShippingAddress_SubmittedOrder_ThrowsAndKeepsOldAddress()
    {
        // Arrange
        var order = TestData.SubmittedOrder();
        var oldAddress = order.ShippingAddress;

        // Act
        Assert.Throws<OrderNotEditableException>(
            () => order.SetShippingAddress(TestData.NewAddress(city: "Томск")));

        // Assert
        Assert.Equal(oldAddress, order.ShippingAddress);
    }

    [Theory]
    [InlineData(OrderStatus.Paid)]
    [InlineData(OrderStatus.Cancelled)]
    public void SetShippingAddress_NonPendingStatus_Throws(OrderStatus status)
    {
        var order = TestData.OrderInStatus(status);

        Assert.Throws<OrderNotEditableException>(() => order.SetShippingAddress(TestData.NewAddress()));
    }
}
