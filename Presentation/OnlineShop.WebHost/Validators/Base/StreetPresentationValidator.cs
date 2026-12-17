using OnlineShop.ValueObjects;
using OnlineShop.ValueObjects.Validators;
using FluentValidation;

namespace OnlineShop.WebHost.Validators.Base
{
    public class StreetPresentationValidator : AbstractValidator<string>
    {
        public StreetPresentationValidator()
        {
            RuleFor(x => x)
                .NotNull()
                .NotEmpty()
                .MaximumLength(ShippingAddress.MaxStreetLength);
        }
    }
}
