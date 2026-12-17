using OnlineShop.ValueObjects;
using OnlineShop.ValueObjects.Validators;
using FluentValidation;

namespace OnlineShop.WebHost.Validators.Base
{
    public class CountryPresentationValidator : AbstractValidator<string>
    {
        public CountryPresentationValidator()
        {
            RuleFor(x => x)
                .NotNull()
                .NotEmpty()
                .MaximumLength(ShippingAddress.MaxCountryLength);
        }
    }
}
