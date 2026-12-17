using OnlineShop.ValueObjects;
using OnlineShop.ValueObjects.Validators;
using FluentValidation;

namespace OnlineShop.WebHost.Validators.Base
{
    public class ZipCodePresentationValidator : AbstractValidator<string>
    {
        public ZipCodePresentationValidator()
        {
            RuleFor(x => x)
                .NotNull()
                .NotEmpty()
                .MaximumLength(ShippingAddress.MaxZipCodeLength);
        }
    }
}
