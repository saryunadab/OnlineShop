using FluentValidation;
using OnlineShop.WebHost.Requests.Order;
using OnlineShop.WebHost.Validators.Base;

namespace OnlineShop.WebHost.Validators.Order
{
    public class ShippingAddressValidator : AbstractValidator<ShippingAddressRequest>
    {
        public ShippingAddressValidator()
        {
            RuleFor(address => address.Street)
                .SetValidator(new StreetPresentationValidator());

            RuleFor(address => address.City)
                .SetValidator(new CityPresentationValidator());

            RuleFor(address => address.ZipCode)
                .SetValidator(new ZipCodePresentationValidator());

            RuleFor(address => address.Country)
                .SetValidator(new CountryPresentationValidator());
        }
    }
}
