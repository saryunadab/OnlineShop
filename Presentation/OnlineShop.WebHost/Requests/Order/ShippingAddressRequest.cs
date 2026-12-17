namespace OnlineShop.WebHost.Requests.Order
{
    public record class ShippingAddressRequest(string Street, string City, string ZipCode, string Country);
}
