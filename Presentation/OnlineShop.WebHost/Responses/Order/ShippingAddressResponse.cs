namespace OnlineShop.WebHost.Responses.Order
{
    public record class ShippingAddressResponse(string Street, string City, string ZipCode, string Country);
}
