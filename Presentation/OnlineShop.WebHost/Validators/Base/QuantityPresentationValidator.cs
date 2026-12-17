using OnlineShop.ValueObjects;
using OnlineShop.ValueObjects.Validators;
using FluentValidation;

namespace OnlineShop.WebHost.Validators.Base
{
    public class QuantityPresentationValidator : AbstractValidator<int>
    {
        public QuantityPresentationValidator()
        {
            RuleFor(x => x)
                .InclusiveBetween(QuantityValidator.MinValue, QuantityValidator.MaxValue);
        }
    }
}
