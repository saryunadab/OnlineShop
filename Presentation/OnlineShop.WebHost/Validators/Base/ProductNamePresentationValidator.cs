using OnlineShop.ValueObjects;
using OnlineShop.ValueObjects.Validators;
using FluentValidation;

namespace OnlineShop.WebHost.Validators.Base
{
    public class ProductNamePresentationValidator : AbstractValidator<string>
    {
        public ProductNamePresentationValidator()
        {
            RuleFor(x => x)
                .NotNull()
                .NotEmpty()
                .MaximumLength(ProductNameValidator.MAX_LENGTH);
        }
    }
}
